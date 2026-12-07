using System.Collections.Generic;
using UnityEngine;

namespace PaletteRoom
{
    /// <summary>
    /// Bedroom, living-room and office/decor pieces added to the catalog: bed, wardrobe, accent chair,
    /// sideboard, arc lamp, ladder shelf, filing cabinet, floor cushion, wall clock and basket. Like the
    /// rest, legs, wood and metal follow the current <see cref="FurnitureStyle"/>. Roots sit on the floor
    /// and face +Z; the clock's root is the bottom-centre of its back face.
    /// </summary>
    public partial class FurnitureFactory
    {
        bool BuildNew(Builder b, FurnitureKind kind, FurnitureVariant v)
        {
            switch (kind)
            {
                case FurnitureKind.Bed: Bed(b, v); return true;
                case FurnitureKind.Wardrobe: Wardrobe(b, v); return true;
                case FurnitureKind.AccentChair: AccentChair(b, v); return true;
                case FurnitureKind.Sideboard: Sideboard(b, v); return true;
                case FurnitureKind.ArcLamp: ArcLamp(b, v); return true;
                case FurnitureKind.LadderShelf: LadderShelf(b, v); return true;
                case FurnitureKind.FilingCabinet: Drawers(b, v, columns: 1, rows: Mathf.Max(1, v.cells.y)); return true;
                case FurnitureKind.FloorCushion: FloorCushion(b, v); return true;
                case FurnitureKind.WallClock: WallClock(b, v); return true;
                case FurnitureKind.Basket: Basket(b, v); return true;
                default: return false;
            }
        }

        void Bed(Builder b, FurnitureVariant v)
        {
            // Upholstered headboard, a platform base on short legs, mattress, a duvet over the foot end
            // and one pillow per sleeper. The headboard is at the back (-Z); the foot faces the room.
            float w = v.size.x, h = v.size.y, d = v.size.z;
            const float legs = 0.1f, baseH = 0.22f, mattress = 0.2f, board = 0.08f;
            float baseTop = legs + baseH;
            b.Zone("Frame", ZoneColorSource.Slot, PaletteSlot.Neutral, Paint,
                Part.Box(new Vector3(0f, legs + baseH / 2f, board / 2f), new Vector3(w, baseH, d - board), 0.02f));
            b.Zone("Headboard", ZoneColorSource.ItemRole, PaletteSlot.Dominant, Upholstery,
                Part.Box(new Vector3(0f, legs + (h - legs) / 2f, -d / 2f + board / 2f), new Vector3(w + 0.04f, h - legs, board), 0.035f, 0.01f));
            b.Zone("Mattress", ZoneColorSource.Fixed, PaletteSlot.Neutral, Upholstery,
                Part.Box(new Vector3(0f, baseTop + mattress / 2f, board / 2f + 0.01f), new Vector3(w - 0.04f, mattress, d - board - 0.04f), 0.05f, 0.01f));
            float duvetD = (d - board) * 0.72f;
            b.Zone("Bedding", ZoneColorSource.Slot, PaletteSlot.Secondary, Upholstery,
                Part.Box(new Vector3(0f, baseTop + mattress + 0.02f, d / 2f - duvetD / 2f + 0.01f), new Vector3(w + 0.02f, 0.06f, duvetD), 0.03f, 0.012f),
                // ...hanging over the foot and both sides.
                Part.Box(new Vector3(0f, baseTop + mattress / 2f + 0.03f, d / 2f + 0.012f), new Vector3(w + 0.02f, mattress + 0.08f, 0.03f), 0.012f),
                Part.Box(new Vector3(-(w / 2f + 0.012f), baseTop + mattress / 2f + 0.03f, d / 2f - duvetD / 2f + 0.01f), new Vector3(0.03f, mattress + 0.08f, duvetD), 0.012f),
                Part.Box(new Vector3(w / 2f + 0.012f, baseTop + mattress / 2f + 0.03f, d / 2f - duvetD / 2f + 0.01f), new Vector3(0.03f, mattress + 0.08f, duvetD), 0.012f));
            int sleepers = Mathf.Max(1, v.seats);
            var pillows = new List<Part>();
            float pw = Mathf.Min(0.66f, (w - 0.16f) / sleepers - 0.04f);
            for (int i = 0; i < sleepers; i++)
            {
                float x = -w / 2f + w * (i + 0.5f) / sleepers;
                pillows.Add(Part.Box(new Vector3(x, baseTop + mattress + 0.07f, -d / 2f + board + 0.24f), new Vector3(pw, 0.13f, 0.4f), 0.06f, 0.025f,
                    Quaternion.Euler(-14f, 0f, 0f)));
            }
            b.Zone("Pillows", ZoneColorSource.Slot, PaletteSlot.Accent, Upholstery, pillows.ToArray());
            b.Zone("Legs", ZoneColorSource.Fixed, PaletteSlot.Neutral, LegMaterial, Legs(w / 2f - 0.08f, d / 2f - 0.1f, legs, 0.03f, 0.022f));
        }

        void Wardrobe(Builder b, FurnitureVariant v)
        {
            // Tall two- or three-door wardrobe on a short plinth of legs, with long bar handles.
            float w = v.size.x, h = v.size.y, d = v.size.z;
            const float legs = 0.08f, wall = 0.02f, gap = 0.006f;
            int doors = Mathf.Max(2, v.cells.x);
            float bodyH = h - legs;
            b.Zone("Body", ZoneColorSource.ItemRole, PaletteSlot.Secondary, Paint,
                Part.Box(new Vector3(0f, legs + bodyH / 2f, 0f), new Vector3(w, bodyH, d), 0.012f));
            var fronts = new List<Part>();
            var handles = new List<Part>();
            float dw = (w - 2f * wall - (doors - 1) * gap) / doors;
            for (int i = 0; i < doors; i++)
            {
                float x = -w / 2f + wall + dw / 2f + i * (dw + gap);
                fronts.Add(Part.Box(new Vector3(x, legs + bodyH / 2f, d / 2f + 0.006f), new Vector3(dw, bodyH - 2f * wall, 0.018f), 0.005f));
                // Handles sit by the meeting edges: right side of left doors, left side of the rest.
                float hx = x + (i < doors / 2 ? dw / 2f - 0.05f : -dw / 2f + 0.05f);
                handles.Add(Part.Box(new Vector3(hx, legs + bodyH * 0.55f, d / 2f + 0.03f), new Vector3(0.016f, 0.3f, 0.016f), 0.006f));
            }
            b.Zone("Doors", ZoneColorSource.Slot, PaletteSlot.Neutral, Paint, fronts.ToArray());
            b.Zone("Handles", ZoneColorSource.Fixed, PaletteSlot.Neutral, Metal, handles.ToArray());
            b.Zone("Legs", ZoneColorSource.Fixed, PaletteSlot.Neutral, LegMaterial, Legs(w / 2f - 0.06f, d / 2f - 0.06f, legs, 0.024f, 0.018f));
        }

        void AccentChair(Builder b, FurnitureVariant v)
        {
            // A compact upholstered chair: a slipper chair (no arms) or a club chair with rounded arms,
            // with a loose seat cushion in a contrasting color.
            float w = v.size.x, h = v.size.y, d = v.size.z;
            bool arms = v.seats > 0;
            const float legs = 0.14f, seatTop = 0.44f;
            float arm = arms ? 0.12f : 0f;
            var body = new List<Part>
            {
                Part.Box(new Vector3(0f, legs + 0.09f, 0f), new Vector3(w, 0.18f, d), 0.04f),
                Part.Box(new Vector3(0f, legs + (h - legs) / 2f + 0.05f, -d / 2f + 0.08f), new Vector3(w - 2f * arm, h - legs - 0.1f, 0.14f), 0.06f, 0.01f,
                    Quaternion.Euler(-8f, 0f, 0f)),
            };
            if (arms)
            {
                foreach (float side in new[] { -1f, 1f })
                    body.Add(Part.Box(new Vector3(side * (w - arm) / 2f, legs + 0.2f, 0.02f), new Vector3(arm, 0.4f, d - 0.04f), 0.055f, 0.01f));
            }
            b.Zone("Body", ZoneColorSource.ItemRole, PaletteSlot.Secondary, Upholstery, body.ToArray());
            b.Zone("Cushion", ZoneColorSource.Slot, PaletteSlot.Accent, Upholstery,
                Part.Box(new Vector3(0f, (legs + 0.18f + seatTop) / 2f, 0.06f), new Vector3(w - 2f * arm - 0.02f, seatTop - legs - 0.18f + 0.02f, d - 0.18f), 0.05f, 0.015f));
            b.Zone("Legs", ZoneColorSource.Fixed, PaletteSlot.Neutral, LegMaterial, Legs(w / 2f - 0.06f, d / 2f - 0.07f, legs, 0.022f, 0.015f));
        }

        void Sideboard(Builder b, FurnitureVariant v)
        {
            // Long low sideboard: a row of shallow drawers over a row of doors, knobs, and legs.
            float w = v.size.x, h = v.size.y, d = v.size.z;
            const float legs = 0.16f, wall = 0.02f, gap = 0.006f, drawerH = 0.12f;
            int bays = Mathf.Max(2, v.cells.x);
            float bodyH = h - legs;
            b.Zone("Body", ZoneColorSource.ItemRole, PaletteSlot.Secondary, Paint,
                Part.Box(new Vector3(0f, legs + bodyH / 2f, 0f), new Vector3(w, bodyH, d), 0.01f));
            var drawers = new List<Part>();
            var doors = new List<Part>();
            var knobs = new List<Part>();
            float bw = (w - 2f * wall - (bays - 1) * gap) / bays;
            float doorH = bodyH - 2f * wall - drawerH - gap;
            for (int i = 0; i < bays; i++)
            {
                float x = -w / 2f + wall + bw / 2f + i * (bw + gap);
                float drawerY = legs + bodyH - wall - drawerH / 2f;
                float doorY = legs + wall + doorH / 2f;
                drawers.Add(Part.Box(new Vector3(x, drawerY, d / 2f + 0.006f), new Vector3(bw, drawerH, 0.016f), 0.004f));
                doors.Add(Part.Box(new Vector3(x, doorY, d / 2f + 0.006f), new Vector3(bw, doorH, 0.016f), 0.004f));
                knobs.Add(new Part(Sphere(), new Vector3(x, drawerY, d / 2f + 0.02f), Quaternion.identity, Vector3.one * 0.022f));
                knobs.Add(new Part(Sphere(), new Vector3(x + (i % 2 == 0 ? bw : -bw) * 0.38f, doorY + doorH * 0.3f, d / 2f + 0.02f), Quaternion.identity, Vector3.one * 0.022f));
            }
            b.Zone("Drawer Fronts", ZoneColorSource.Slot, PaletteSlot.Accent, Paint, drawers.ToArray());
            b.Zone("Doors", ZoneColorSource.Slot, PaletteSlot.Neutral, Paint, doors.ToArray());
            b.Zone("Knobs", ZoneColorSource.Fixed, PaletteSlot.Neutral, Metal, knobs.ToArray());
            b.Zone("Legs", ZoneColorSource.Fixed, PaletteSlot.Neutral, LegMaterial, Legs(w / 2f - 0.08f, d / 2f - 0.06f, legs, 0.024f, 0.017f));
        }

        void ArcLamp(Builder b, FurnitureVariant v)
        {
            // A heavy round base, a metal arm that rises and arcs forward, and a dome shade hanging over a
            // sofa or table. Only the base stands on the floor, so only it blocks floor space.
            float reach = v.size.z, h = v.size.y;
            const float baseR = 0.17f, baseH = 0.05f, armR = 0.012f;
            var foot = MeshKit.Lathe(new[] { new Vector2(0f, 0f), new Vector2(baseR, 0f), new Vector2(baseR, baseH * 0.7f),
                new Vector2(baseR * 0.85f, baseH), new Vector2(0f, baseH) }, 40);
            b.Zone("Base", ZoneColorSource.Slot, PaletteSlot.Neutral, Paint, new Part(foot, Vector3.zero, Quaternion.identity));

            // The arm follows a quadratic curve from the base, up, then out to above the shade.
            var p0 = new Vector3(0f, baseH, 0f);
            var p1 = new Vector3(0f, h * 1.15f, -reach * 0.1f);
            var p2 = new Vector3(0f, h - 0.05f, reach);
            Vector3 Curve(float t) => (1 - t) * (1 - t) * p0 + 2 * (1 - t) * t * p1 + t * t * p2;
            var arm = new List<Part>();
            const int segments = 14;
            for (int i = 0; i < segments; i++)
            {
                var a = Curve(i / (float)segments);
                var c = Curve((i + 1) / (float)segments);
                var dir = c - a;
                arm.Add(new Part(MeshKit.TaperedLeg(dir.magnitude + 0.004f, armR, armR), a, Quaternion.FromToRotation(Vector3.up, dir)));
            }
            b.Zone("Arm", ZoneColorSource.Fixed, PaletteSlot.Neutral, Metal, arm.ToArray());

            var shadeTop = p2 - Vector3.up * 0.06f;
            var dome = MeshKit.Lathe(new[] { new Vector2(0.025f, 0.2f), new Vector2(0.12f, 0.17f), new Vector2(0.2f, 0.08f), new Vector2(0.22f, 0f) }, 36, capEnds: false);
            b.Zone("Shade", ZoneColorSource.ItemRole, PaletteSlot.Accent, Paint,
                new Part(dome, shadeTop - Vector3.up * 0.2f, Quaternion.identity), doubleSided: true);
            b.Zone("Bulb", ZoneColorSource.Fixed, PaletteSlot.Neutral, Bulb, false,
                new Part(Sphere(), shadeTop - Vector3.up * 0.15f, Quaternion.identity, Vector3.one * 0.08f));
            b.AddCollider(new Vector3(0f, h / 2f, 0f), new Vector3(baseR * 2f, h, baseR * 2f));
        }

        void LadderShelf(Builder b, FurnitureVariant v)
        {
            // A ladder bookcase that leans back against the wall: two rails and shelves that get shallower
            // toward the top, styled with books.
            float w = v.size.x, h = v.size.y, d = v.size.z;
            int shelves = Mathf.Max(3, v.cells.y);
            const float rail = 0.035f, lean = 10f, t = 0.022f;
            float railLen = h / Mathf.Cos(lean * Mathf.Deg2Rad);
            // The rails' feet are at the front; the tops lean back to the wall.
            var tilt = Quaternion.Euler(-lean, 0f, 0f);
            var footZ = d / 2f - rail;
            var rails = new List<Part>();
            foreach (float side in new[] { -1f, 1f })
                rails.Add(Part.Box(new Vector3(side * (w - rail) / 2f, 0f, footZ) + tilt * new Vector3(0f, railLen / 2f, 0f),
                    new Vector3(rail, railLen, rail), 0.006f, 0f, tilt));
            b.Zone("Frame", ZoneColorSource.Fixed, PaletteSlot.Neutral, Oak, rails.ToArray());

            var boards = new List<Part>();
            var books = new List<Part>();
            float[] heights = { 0.22f, 0.19f, 0.25f, 0.2f, 0.23f };
            for (int i = 0; i < shelves; i++)
            {
                float y = 0.1f + i * (h - 0.25f) / (shelves - 1);
                float back = -Mathf.Tan(lean * Mathf.Deg2Rad) * y; // how far the rails have leaned back at this height
                float depth = Mathf.Lerp(d - 0.04f, d * 0.4f, i / (float)(shelves - 1));
                float z = footZ + back - depth / 2f + rail / 2f;
                boards.Add(Part.Box(new Vector3(0f, y, z), new Vector3(w - 2f * rail, t, depth), 0.004f));
                if (i % 2 == 0 && depth > 0.18f)
                {
                    float x = -w / 2f + rail + 0.03f + (i % 4 == 0 ? 0f : w * 0.3f);
                    for (int k = 0; k < 4; k++)
                    {
                        float bh = heights[(k + i) % heights.Length];
                        books.Add(Part.Box(new Vector3(x, y + t / 2f + bh / 2f, z), new Vector3(0.028f, bh, Mathf.Min(0.16f, depth - 0.04f)), 0.003f));
                        x += 0.032f;
                    }
                }
            }
            b.Zone("Shelf", ZoneColorSource.ItemRole, PaletteSlot.Secondary, Paint, boards.ToArray());
            b.Zone("Books", ZoneColorSource.Slot, PaletteSlot.Accent, Paint, books.ToArray());
        }

        void FloorCushion(Builder b, FurnitureVariant v)
        {
            // A big tufted floor cushion: square or round, with a piped edge and a center button.
            float w = v.size.x, h = v.size.y, d = v.size.z;
            bool round = v.seats > 0;
            if (round)
            {
                var pad = MeshKit.Lathe(new[] { new Vector2(0f, 0f), new Vector2(w * 0.46f, 0f), new Vector2(w * 0.5f, h * 0.5f),
                    new Vector2(w * 0.46f, h), new Vector2(0f, h * 0.88f) }, 40);
                b.Zone("Cover", ZoneColorSource.ItemRole, PaletteSlot.Accent, Upholstery, new Part(pad, Vector3.zero, Quaternion.identity));
                var seam = MeshKit.Lathe(new[] { new Vector2(w * 0.495f, h * 0.45f), new Vector2(w * 0.5f, h * 0.55f) }, 40, capEnds: false);
                b.Zone("Piping", ZoneColorSource.Slot, PaletteSlot.Neutral, Upholstery, new Part(seam, Vector3.zero, Quaternion.identity), doubleSided: true);
            }
            else
            {
                b.Zone("Cover", ZoneColorSource.ItemRole, PaletteSlot.Accent, Upholstery,
                    Part.Box(new Vector3(0f, h / 2f, 0f), new Vector3(w, h, d), h * 0.45f, 0.03f));
                b.Zone("Piping", ZoneColorSource.Slot, PaletteSlot.Neutral, Upholstery,
                    Part.Box(new Vector3(0f, h / 2f, 0f), new Vector3(w + 0.006f, 0.012f, d + 0.006f), 0.006f));
            }
            b.Zone("Button", ZoneColorSource.Slot, PaletteSlot.Highlight, Upholstery,
                new Part(Sphere(), new Vector3(0f, round ? h * 0.88f : h + 0.005f, 0f), Quaternion.identity, new Vector3(0.04f, 0.02f, 0.04f)));
        }

        void WallClock(Builder b, FurnitureVariant v)
        {
            // A round wall clock: colored rim, pale face, twelve hour marks and two hands at ten past ten.
            float r = v.size.x / 2f;
            const float depth = 0.04f;
            var facing = Quaternion.Euler(90f, 0f, 0f); // lathe axis from up to out of the wall
            var centre = new Vector3(0f, r, 0f);
            var rim = MeshKit.Lathe(new[] { new Vector2(r * 0.9f, 0f), new Vector2(r, 0f), new Vector2(r, depth), new Vector2(r * 0.9f, depth), new Vector2(r * 0.9f, 0f) },
                48, capEnds: false);
            b.Zone("Rim", ZoneColorSource.ItemRole, PaletteSlot.Accent, Paint, new Part(rim, centre, facing), doubleSided: true);
            var face = MeshKit.Lathe(new[] { new Vector2(0f, 0f), new Vector2(r * 0.91f, 0f), new Vector2(r * 0.91f, 0.006f), new Vector2(0f, 0.006f) }, 48);
            b.Zone("Face", ZoneColorSource.Slot, PaletteSlot.Neutral, Paint, new Part(face, centre + Vector3.forward * 0.01f, facing));

            float front = 0.018f;
            var marks = new List<Part>();
            for (int i = 0; i < 12; i++)
            {
                var turn = Quaternion.Euler(0f, 0f, -30f * i);
                float len = i % 3 == 0 ? r * 0.14f : r * 0.07f;
                marks.Add(Part.Box(centre + turn * new Vector3(0f, r * 0.78f, 0f) + Vector3.forward * front,
                    new Vector3(r * 0.025f, len, 0.003f), 0.001f, 0f, turn));
            }
            Part Hand(float angle, float length, float width) =>
                Part.Box(centre + Quaternion.Euler(0f, 0f, -angle) * new Vector3(0f, length / 2f - r * 0.06f, 0f) + Vector3.forward * (front + 0.004f),
                    new Vector3(width, length, 0.003f), 0.001f, 0f, Quaternion.Euler(0f, 0f, -angle));
            marks.Add(Hand(305f, r * 0.55f, r * 0.04f)); // hour hand at ten
            marks.Add(Hand(60f, r * 0.78f, r * 0.028f)); // minute hand at ten past
            b.Zone("Hands", ZoneColorSource.Fixed, PaletteSlot.Neutral, Metal, marks.ToArray());
            b.AddCollider(new Vector3(0f, r, depth / 2f), new Vector3(2f * r, 2f * r, depth));
        }

        void Basket(Builder b, FurnitureVariant v)
        {
            // A woven floor basket, slightly flared, with a contrasting rim and two rope handles.
            float w = v.size.x, h = v.size.y, r = w / 2f;
            var body = MeshKit.Lathe(new[] { new Vector2(0f, 0f), new Vector2(r * 0.82f, 0f), new Vector2(r * 0.92f, h * 0.5f),
                new Vector2(r, h), new Vector2(r * 0.94f, h), new Vector2(r * 0.86f, h * 0.5f), new Vector2(r * 0.76f, 0.02f), new Vector2(0f, 0.02f) }, 40);
            b.Zone("Weave", ZoneColorSource.ItemRole, PaletteSlot.Accent, Rug, new Part(body, Vector3.zero, Quaternion.identity));
            var band = MeshKit.Lathe(new[] { new Vector2(r + 0.004f, h - 0.04f), new Vector2(r + 0.006f, h) }, 40, capEnds: false);
            b.Zone("Rim", ZoneColorSource.Slot, PaletteSlot.Neutral, Upholstery, new Part(band, Vector3.zero, Quaternion.identity), doubleSided: true);
            var handles = new List<Part>();
            foreach (float side in new[] { -1f, 1f })
                handles.Add(Part.Box(new Vector3(side * (r + 0.01f), h - 0.07f, 0f), new Vector3(0.014f, 0.04f, r * 0.6f), 0.007f));
            b.Zone("Handles", ZoneColorSource.Fixed, PaletteSlot.Neutral, Oak, handles.ToArray());
        }
    }
}
