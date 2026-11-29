"""Generates Palette Room's spoken tutorial with text-to-speech (offline).

Two engines:
  kokoro  (default) Kokoro-82M, an open (Apache-2.0) model that sounds far more natural than Piper.
          Uses the same "af_heart" English voice and Kokoro setup as the SpatialML_Words project.
  piper   the older Piper voice (en_US-ljspeech-medium), shared with SpatialML_Words.
Runs on a PC as a build step; only the .ogg files it writes ship in the app, not the model.

Reads  Assets/PaletteRoom/Resources/Tutorial/tutorial.json
Writes Assets/PaletteRoom/Resources/Tutorial/Voice/<step id>.ogg
       Assets/PaletteRoom/Resources/Tutorial/Voice/manifest.json (text, voice and hash per clip)
A clip is only regenerated when its text or voice changes, so re-running after editing a step is quick.
Each step says its "say" text if it has one, else "title. body tryIt".

Run with the SpatialML_Words Kokoro venv (see its tools/generate_tour_audio.py for setting that up):
  "<SpatialML_Words>/Builds/kokoro-venv/Scripts/python.exe" tools/generate_narration.py [--force]
or with Piper:
  "<SpatialML_Words>/Builds/piper-venv/Scripts/python.exe" tools/generate_narration.py --engine piper [--voices <folder>]
"""
import argparse, hashlib, json, os, sys

import numpy as np
import soundfile as sf

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TUTORIAL = os.path.join(ROOT, "Assets", "PaletteRoom", "Resources", "Tutorial", "tutorial.json")
OUT = os.path.join(ROOT, "Assets", "PaletteRoom", "Resources", "Tutorial", "Voice")
DEFAULT_PIPER_VOICES = os.path.join(os.path.dirname(ROOT), "..", "SpatialML_Words", "Builds", "piper-voices")

# Kokoro: a warm, natural American English narrator at Kokoro's 24 kHz.
KOKORO_REPO = "hexgrad/Kokoro-82M"
KOKORO_VOICE = "af_heart"
KOKORO_SPEED = 1.0
KOKORO_RATE = 24000
PIPER_VOICE = "en_US-ljspeech-medium"

TARGET_PEAK = 0.89          # about -1 dBFS
SILENCE = 0.01
PAD_SECONDS = 0.08
SENTENCE_GAP = 0.2          # a breath between the chunks Kokoro speaks


def spoken_text(step):
    if step.get("say"):
        return step["say"].strip()
    parts = [step.get("title", "").strip().rstrip(".") + ".", step.get("body", "").strip(), step.get("tryIt", "").strip()]
    text = " ".join(p for p in parts if p and p != ".")
    # Read "+" as the word; the card shows the symbol.
    return text.replace("Press +", "Press plus").replace("each +", "each plus").replace("Each +", "Each plus")


def clip_hash(text, voice):
    return hashlib.sha1(f"{voice}|{text}".encode("utf-8")).hexdigest()[:16]


def finish(parts, rate):
    """Joins chunks with short pauses, trims the quiet ends and normalises the level."""
    gap = np.zeros(int(rate * SENTENCE_GAP), dtype=np.float32)
    joined = []
    for i, p in enumerate(parts):
        if i:
            joined.append(gap)
        joined.append(np.asarray(p, dtype=np.float32))
    audio = np.concatenate(joined)
    loud = np.flatnonzero(np.abs(audio) > SILENCE)
    if len(loud):
        pad = int(rate * PAD_SECONDS)
        audio = audio[max(0, loud[0] - pad): loud[-1] + pad]
    peak = float(np.max(np.abs(audio))) if len(audio) else 0.0
    if peak > 0:
        audio = audio * (TARGET_PEAK / peak)
    return audio


def kokoro_engine():
    from kokoro import KPipeline  # only in the Kokoro venv
    pipeline = KPipeline(lang_code="a", repo_id=KOKORO_REPO)

    def speak(text):
        parts = []
        for result in pipeline(text, voice=KOKORO_VOICE, speed=KOKORO_SPEED):
            audio = result.audio if hasattr(result, "audio") else result[2]
            if audio is not None:
                parts.append(audio.numpy() if hasattr(audio, "numpy") else audio)
        if not parts:
            sys.exit(f"Kokoro produced no audio for '{text}'")
        return finish(parts, KOKORO_RATE), KOKORO_RATE

    return f"kokoro:{KOKORO_REPO.split('/')[-1]}:{KOKORO_VOICE}:{KOKORO_SPEED}", speak


def piper_engine(voices):
    from piper import PiperVoice  # only in the Piper venv
    model = os.path.join(voices, PIPER_VOICE + ".onnx")
    if not os.path.exists(model):
        sys.exit(f"Voice not found: {model}")
    voice = PiperVoice.load(model)

    def speak(text):
        chunks = list(voice.synthesize(text))
        rate = chunks[0].sample_rate
        return finish([c.audio_float_array for c in chunks], rate), rate

    return PIPER_VOICE, speak


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--engine", choices=["kokoro", "piper"], default="kokoro")
    parser.add_argument("--voices", default=os.path.normpath(DEFAULT_PIPER_VOICES), help="folder with the Piper voice (piper engine)")
    parser.add_argument("--force", action="store_true", help="regenerate every clip")
    args = parser.parse_args()

    with open(TUTORIAL, encoding="utf-8") as f:
        steps = json.load(f)["steps"]
    os.makedirs(OUT, exist_ok=True)
    manifest_path = os.path.join(OUT, "manifest.json")
    manifest = {}
    if os.path.exists(manifest_path):
        with open(manifest_path, encoding="utf-8") as f:
            manifest = json.load(f)

    voice_name, speak = kokoro_engine() if args.engine == "kokoro" else piper_engine(args.voices)
    made = kept = 0
    ids = set()
    for step in steps:
        sid = step["id"]
        ids.add(sid)
        text = spoken_text(step)
        h = clip_hash(text, voice_name)
        path = os.path.join(OUT, sid + ".ogg")
        if not args.force and manifest.get(sid, {}).get("hash") == h and os.path.exists(path):
            kept += 1
            continue
        audio, rate = speak(text)
        sf.write(path, audio, rate, format="OGG", subtype="VORBIS")
        manifest[sid] = {"text": text, "voice": voice_name, "hash": h, "seconds": round(len(audio) / rate, 2)}
        made += 1
        print(f"  {sid}: {len(audio) / rate:.1f} s")
    # Steps that were removed from the tutorial take their clips with them.
    for sid in list(manifest):
        if sid not in ids:
            manifest.pop(sid)
            stale = os.path.join(OUT, sid + ".ogg")
            if os.path.exists(stale):
                os.remove(stale)
    with open(manifest_path, "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=2, ensure_ascii=False)
    print(f"Narration ({voice_name}): {made} made, {kept} unchanged, in {OUT}")


if __name__ == "__main__":
    main()
