using System.Collections.Generic;
using System.Text;

namespace Mazraati.UI
{
    /// <summary>
    /// Minimal Arabic text shaper for Unity's legacy UI Text, which has no shaping engine
    /// and no bidirectional algorithm. It replaces each letter with its Unicode
    /// presentation form (initial/medial/final/isolated) and reorders the line into
    /// visual order so it draws correctly left to right.
    ///
    /// Limits (documented in PHASE1-NOTES.md): single line labels only, no tashkeel,
    /// no bracket mirroring. Numbers and Latin words keep their own left to right order.
    /// </summary>
    public static class ArabicShaper
    {
        private const int Isolated = 1;
        private const int Final = 2;
        private const int Initial = 3;
        private const int Medial = 4;

        // base letter, isolated, final, initial, medial  (0 = form does not exist)
        private static readonly int[][] Table = new int[][]
        {
            new int[] { 0x0621, 0xFE80, 0x0000, 0x0000, 0x0000 },
            new int[] { 0x0622, 0xFE81, 0xFE82, 0x0000, 0x0000 },
            new int[] { 0x0623, 0xFE83, 0xFE84, 0x0000, 0x0000 },
            new int[] { 0x0624, 0xFE85, 0xFE86, 0x0000, 0x0000 },
            new int[] { 0x0625, 0xFE87, 0xFE88, 0x0000, 0x0000 },
            new int[] { 0x0626, 0xFE89, 0xFE8A, 0xFE8B, 0xFE8C },
            new int[] { 0x0627, 0xFE8D, 0xFE8E, 0x0000, 0x0000 },
            new int[] { 0x0628, 0xFE8F, 0xFE90, 0xFE91, 0xFE92 },
            new int[] { 0x0629, 0xFE93, 0xFE94, 0x0000, 0x0000 },
            new int[] { 0x062A, 0xFE95, 0xFE96, 0xFE97, 0xFE98 },
            new int[] { 0x062B, 0xFE99, 0xFE9A, 0xFE9B, 0xFE9C },
            new int[] { 0x062C, 0xFE9D, 0xFE9E, 0xFE9F, 0xFEA0 },
            new int[] { 0x062D, 0xFEA1, 0xFEA2, 0xFEA3, 0xFEA4 },
            new int[] { 0x062E, 0xFEA5, 0xFEA6, 0xFEA7, 0xFEA8 },
            new int[] { 0x062F, 0xFEA9, 0xFEAA, 0x0000, 0x0000 },
            new int[] { 0x0630, 0xFEAB, 0xFEAC, 0x0000, 0x0000 },
            new int[] { 0x0631, 0xFEAD, 0xFEAE, 0x0000, 0x0000 },
            new int[] { 0x0632, 0xFEAF, 0xFEB0, 0x0000, 0x0000 },
            new int[] { 0x0633, 0xFEB1, 0xFEB2, 0xFEB3, 0xFEB4 },
            new int[] { 0x0634, 0xFEB5, 0xFEB6, 0xFEB7, 0xFEB8 },
            new int[] { 0x0635, 0xFEB9, 0xFEBA, 0xFEBB, 0xFEBC },
            new int[] { 0x0636, 0xFEBD, 0xFEBE, 0xFEBF, 0xFEC0 },
            new int[] { 0x0637, 0xFEC1, 0xFEC2, 0xFEC3, 0xFEC4 },
            new int[] { 0x0638, 0xFEC5, 0xFEC6, 0xFEC7, 0xFEC8 },
            new int[] { 0x0639, 0xFEC9, 0xFECA, 0xFECB, 0xFECC },
            new int[] { 0x063A, 0xFECD, 0xFECE, 0xFECF, 0xFED0 },
            new int[] { 0x0641, 0xFED1, 0xFED2, 0xFED3, 0xFED4 },
            new int[] { 0x0642, 0xFED5, 0xFED6, 0xFED7, 0xFED8 },
            new int[] { 0x0643, 0xFED9, 0xFEDA, 0xFEDB, 0xFEDC },
            new int[] { 0x0644, 0xFEDD, 0xFEDE, 0xFEDF, 0xFEE0 },
            new int[] { 0x0645, 0xFEE1, 0xFEE2, 0xFEE3, 0xFEE4 },
            new int[] { 0x0646, 0xFEE5, 0xFEE6, 0xFEE7, 0xFEE8 },
            new int[] { 0x0647, 0xFEE9, 0xFEEA, 0xFEEB, 0xFEEC },
            new int[] { 0x0648, 0xFEED, 0xFEEE, 0x0000, 0x0000 },
            new int[] { 0x0649, 0xFEEF, 0xFEF0, 0x0000, 0x0000 },
            new int[] { 0x064A, 0xFEF1, 0xFEF2, 0xFEF3, 0xFEF4 }
        };

        private static readonly Dictionary<char, int[]> Lookup = BuildLookup();

        private static Dictionary<char, int[]> BuildLookup()
        {
            Dictionary<char, int[]> map = new Dictionary<char, int[]>();
            for (int i = 0; i < Table.Length; i++)
            {
                map[(char)Table[i][0]] = Table[i];
            }
            return map;
        }

        public static bool ContainsArabic(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            for (int i = 0; i < value.Length; i++)
            {
                if (IsArabicLetter(value[i])) return true;
            }
            return false;
        }

        public static bool IsArabicLetter(char c)
        {
            return Lookup.ContainsKey(c) || (c >= 0x0620 && c <= 0x064A) || (c >= 0x066E && c <= 0x06D3);
        }

        private static bool JoinsForward(char c)
        {
            int[] row;
            if (!Lookup.TryGetValue(c, out row)) return false;
            return row[Initial] != 0;
        }

        /// <summary>Logical Arabic text in, string ready to draw in a left-to-right Text component.</summary>
        public static string Shape(string logical)
        {
            if (string.IsNullOrEmpty(logical)) return string.Empty;
            if (!ContainsArabic(logical)) return logical;

            List<char> shaped = new List<char>(logical.Length);
            int i = 0;
            while (i < logical.Length)
            {
                char c = logical[i];

                // tashkeel and tatweel are dropped: they need mark positioning we do not do yet
                if ((c >= 0x064B && c <= 0x0652) || c == 0x0670 || c == 0x0640)
                {
                    i++;
                    continue;
                }

                bool prevJoins = i > 0 && JoinsForward(logical[i - 1]);
                char next = (i + 1 < logical.Length) ? logical[i + 1] : '\0';
                bool nextLetter = next != '\0' && IsArabicLetter(next);

                int[] row;
                if (c == 0x0644 && nextLetter && Lookup.TryGetValue(next, out row) && IsAlefFamily(next))
                {
                    // lam + alef becomes one ligature glyph
                    int ligature = LigatureFor(next, prevJoins);
                    if (ligature != 0)
                    {
                        shaped.Add((char)ligature);
                        i += 2;
                        continue;
                    }
                }

                if (Lookup.TryGetValue(c, out row))
                {
                    int form;
                    if (prevJoins && nextLetter) form = Medial;
                    else if (prevJoins) form = Final;
                    else if (nextLetter) form = Initial;
                    else form = Isolated;

                    int code = row[form];
                    if (code == 0) code = row[Isolated];
                    shaped.Add((char)code);
                }
                else
                {
                    shaped.Add(c);
                }
                i++;
            }

            return ToVisualOrder(shaped);
        }

        private static bool IsAlefFamily(char c)
        {
            return c == 0x0627 || c == 0x0622 || c == 0x0623 || c == 0x0625;
        }

        private static int LigatureFor(char alef, bool prevJoins)
        {
            switch (alef)
            {
                case (char)0x0622: return prevJoins ? 0xFEF6 : 0xFEF5;
                case (char)0x0623: return prevJoins ? 0xFEF8 : 0xFEF7;
                case (char)0x0625: return prevJoins ? 0xFEFA : 0xFEF9;
                case (char)0x0627: return prevJoins ? 0xFEFC : 0xFEFB;
                default: return 0;
            }
        }

        private static bool IsLatinRun(char c)
        {
            return c < 128 && ((c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '.' || c == ':' || c == '+' || c == '%');
        }

        private static string ToVisualOrder(List<char> logical)
        {
            List<char> reversed = new List<char>(logical.Count);
            for (int i = logical.Count - 1; i >= 0; i--) reversed.Add(logical[i]);

            StringBuilder sb = new StringBuilder(reversed.Count);
            int index = 0;
            while (index < reversed.Count)
            {
                if (IsLatinRun(reversed[index]))
                {
                    int end = index;
                    while (end < reversed.Count && IsLatinRun(reversed[end])) end++;
                    for (int k = end - 1; k >= index; k--) sb.Append(reversed[k]);
                    index = end;
                }
                else
                {
                    sb.Append(reversed[index]);
                    index++;
                }
            }
            return sb.ToString();
        }
    }
}
