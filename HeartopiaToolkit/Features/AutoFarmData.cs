using UnityEngine;

namespace HeartopiaToolkit.Features
{
    /// <summary>
    /// Static spawn tables for <see cref="AutoFarmFeature"/> (berries + mushrooms).
    /// Values copied verbatim from the WEALLSKID 3.0 constructor (HeartopiaComplete.cs ~7487-7673).
    /// Kept out of Data/GameData.cs so the Auto Farm module owns its own data.
    /// </summary>
    public static class AutoFarmData
    {
        /// <summary>Index 0..4 = single mushroom species, index 5 = all five species combined.</summary>
        public static readonly string[] MushroomTypeNames = new string[6]
        {
            "黑松露", "普通蘑菇", "平菇", "香菇", "牛肝菌", "全部蘑菇"
        };

        public static readonly Vector3[] Blueberries = new Vector3[72]
        {
            new Vector3(-5.86f, 23.17f, 99.33f),
            new Vector3(-14.15f, 22.26f, 105.27f),
            new Vector3(-28.76f, 20.56f, 113.32f),
            new Vector3(-40.26f, 20.28f, 115.89f),
            new Vector3(-58.97f, 20.68f, 117.67f),
            new Vector3(-65.91f, 20.14f, 123.47f),
            new Vector3(-78.43f, 20.29f, 121.14f),
            new Vector3(-93.45f, 20.52f, 118.26f),
            new Vector3(21.94f, 22.14f, 98.96f),
            new Vector3(37.23f, 20.74f, 100.19f),
            new Vector3(47.98f, 21.6f, 94.41f),
            new Vector3(64.27f, 21f, 94.7f),
            new Vector3(76.87f, 20.5f, 97.59f),
            new Vector3(80.03f, 20.47f, 108.47f),
            new Vector3(74.95f, 20.64f, 137.79f),
            new Vector3(45.61f, 20.67f, 141.06f),
            new Vector3(24.01f, 21.66f, 146.53f),
            new Vector3(9.77f, 21.48f, 147.94f),
            new Vector3(-23.05f, 20.09f, 158.1f),
            new Vector3(-44.83f, 19.96f, 164.72f),
            new Vector3(97.88f, 22.73f, 52.9f),
            new Vector3(100.22f, 22.88f, 43.81f),
            new Vector3(97.27f, 23.1f, 67.74f),
            new Vector3(121.26f, 23.08f, 84.34f),
            new Vector3(137.91f, 23.15f, 82.24f),
            new Vector3(142.78f, 22.95f, 63.66f),
            new Vector3(123.6f, 22.89f, 43.15f),
            new Vector3(96.94f, 22.82f, 28.91f),
            new Vector3(97.84f, 22.82f, 18.08f),
            new Vector3(97.85f, 22.83f, 7.06f),
            new Vector3(103.39f, 22.97f, 1.14f),
            new Vector3(110.07f, 21.81f, -11.87f),
            new Vector3(124.84f, 22.04f, -4.28f),
            new Vector3(93.88f, 21.75f, -22.81f),
            new Vector3(89.69f, 21.88f, -30.47f),
            new Vector3(93.98f, 21.57f, -41.11f),
            new Vector3(89.38f, 20.78f, -58.92f),
            new Vector3(82.51f, 20.87f, -63.06f),
            new Vector3(75.68f, 20.65f, -76.41f),
            new Vector3(76.12f, 20.53f, -86.39f),
            new Vector3(-102.05f, 19.36f, -70.15f),
            new Vector3(-96.11f, 19.69f, -77.12f),
            new Vector3(-91.35f, 19.47f, -92.45f),
            new Vector3(-111.74f, 19.18f, -60.99f),
            new Vector3(-117.23f, 19.84f, -54.52f),
            new Vector3(-118.64f, 19.95f, -42.71f),
            new Vector3(-120.71f, 20.37f, -28.66f),
            new Vector3(-123.18f, 19.91f, -26.54f),
            new Vector3(-127.92f, 21.14f, -3.41f),
            new Vector3(-129.59f, 20.66f, 27.85f),
            new Vector3(-132.93f, 21.48f, 48.36f),
            new Vector3(-131.08f, 21.88f, 66.78f),
            new Vector3(-132.79f, 21.7f, 75.47f),
            new Vector3(-135.89f, 23.12f, 86.09f),
            new Vector3(-16.93f, 20.17f, 140.75f),
            new Vector3(-68.31f, 20.36f, 143.23f),
            new Vector3(-82.89f, 20.23f, 159.33f),
            new Vector3(-97.04f, 20.14f, 165.01f),
            new Vector3(-116.84f, 20.05f, 148.01f),
            new Vector3(-112.68f, 20.21f, 124.94f),
            new Vector3(-105.49f, 20.18f, 119.81f),
            new Vector3(31.73f, 21.5f, 124.29f),
            new Vector3(141.92f, 23.06f, 24.95f),
            new Vector3(141.98f, 22.85f, 8.89f),
            new Vector3(149.34f, 20.9f, -25.04f),
            new Vector3(126.56f, 21.47f, -57.81f),
            new Vector3(109.28f, 21.17f, -61.6f),
            new Vector3(112.94f, 20.65f, -109.74f),
            new Vector3(-125.76f, 21.13f, 5.11f),
            new Vector3(-123.9f, 21.98f, 19.82f),
            new Vector3(5.07f, 23.09f, 97.91f),
            new Vector3(127.5f, 21.23f, -84.44f)
        };

        public static readonly Vector3[] Raspberries = new Vector3[17]
        {
            new Vector3(-168.1f, 20.1f, -44.82f),
            new Vector3(-159.86f, 19.99f, -60.52f),
            new Vector3(-135.03f, 18.95f, -70.75f),
            new Vector3(-198.25f, 21.78f, -71.53f),
            new Vector3(-124.88f, 19.07f, -113.42f),
            new Vector3(-106.8f, 19.11f, -104.88f),
            new Vector3(-153.52f, 20.7f, -15.07f),
            new Vector3(-173.6f, 20.71f, -7.49f),
            new Vector3(-189.19f, 20.02f, 8.1f),
            new Vector3(-176.01f, 20.65f, 12.34f),
            new Vector3(-201.96f, 19.37f, -18.05f),
            new Vector3(-159.2f, 20.92f, 30.83f),
            new Vector3(-178.5f, 21.6f, 43.58f),
            new Vector3(-193.46f, 23.25f, 38.61f),
            new Vector3(-177.76f, 21.35f, 68.47f),
            new Vector3(-163.76f, 21.49f, 79.07f),
            new Vector3(-160.83f, 19.05f, -103.41f)
        };

        public static readonly Vector3[] BlackTruffle = new Vector3[7]
        {
            new Vector3(258.11917f, 13.1247f, 95.18241f),
            new Vector3(266.56516f, 12.242343f, 95.843796f),
            new Vector3(276.57153f, 14.8467045f, 121.451065f),
            new Vector3(291.32843f, 15.1916895f, 124.70406f),
            new Vector3(296.50623f, 15.075297f, 95.915215f),
            new Vector3(272.0476f, 12.944277f, 109.140396f),
            new Vector3(291.60233f, 13.903f, 105.388466f)
        };

        public static readonly Vector3[] ButtonMushroom = new Vector3[15]
        {
            new Vector3(-219.81989f, 12.863783f, 6.995692f),
            new Vector3(-209.67102f, 14.611914f, 12.280019f),
            new Vector3(-188.10733f, 23.620789f, 52.983383f),
            new Vector3(-206.66837f, 25.580238f, 62.471508f),
            new Vector3(-219.41385f, 26.209476f, 68.286575f),
            new Vector3(-178.53168f, 21.683254f, -28.377129f),
            new Vector3(-178.18193f, 20.800488f, -49.813683f),
            new Vector3(-185.26447f, 21.74638f, -59.166008f),
            new Vector3(-180.07019f, 22.489325f, -76.95044f),
            new Vector3(-167.65816f, 18.155956f, -110.484276f),
            new Vector3(-170.02254f, 16.631662f, -119.88362f),
            new Vector3(-161.0693f, 14.023835f, -132.04854f),
            new Vector3(-180.59276f, 12.251084f, -135.39578f),
            new Vector3(-186.11317f, 14.144576f, -125.92807f),
            new Vector3(-197.95465f, 12.347435f, -127.35137f)
        };

        public static readonly Vector3[] OysterMushroom = new Vector3[18]
        {
            new Vector3(36.603138f, 26.140745f, 212.39085f),
            new Vector3(22.02907f, 23.773409f, 221.24048f),
            new Vector3(12.922014f, 21.23306f, 225.12161f),
            new Vector3(-0.9422143f, 18.496496f, 226.75774f),
            new Vector3(9.433376f, 23.0164f, 206.97453f),
            new Vector3(3.6102583f, 22.964987f, 201.64694f),
            new Vector3(3.932232f, 22.352417f, 184.51535f),
            new Vector3(-28.873367f, 28.37918f, 197.50758f),
            new Vector3(-56.380577f, 28.008535f, 206.6419f),
            new Vector3(-62.117287f, 28.045158f, 194.92166f),
            new Vector3(-101.66217f, 27.97838f, 189.68237f),
            new Vector3(-104.37818f, 27.914513f, 201.19038f),
            new Vector3(-125.654144f, 22.270565f, 199.15884f),
            new Vector3(-132.05075f, 22.796482f, 203.54562f),
            new Vector3(-141.4796f, 22.091063f, 214.19563f),
            new Vector3(-142.21611f, 22.63506f, 229.41994f),
            new Vector3(-138.21072f, 22.624907f, 240.79318f),
            new Vector3(-76.79475f, 28.030216f, 223.54759f)
        };

        public static readonly Vector3[] Shiitake = new Vector3[17]
        {
            new Vector3(-66.63026f, 14.248707f, -169.89787f),
            new Vector3(-70.33565f, 13.24041f, -160.68987f),
            new Vector3(-61.56927f, 11.290156f, -152.04706f),
            new Vector3(-51.771645f, 11.449502f, -136.10144f),
            new Vector3(-62.903843f, 13.680628f, -129.31876f),
            new Vector3(-32.297615f, 18.651884f, -91.30479f),
            new Vector3(-26.793291f, 15.447244f, -96.99345f),
            new Vector3(-12.055031f, 16.39201f, -94.07643f),
            new Vector3(-5.293756f, 15.075087f, -121.86501f),
            new Vector3(9.80363f, 15.104561f, -126.85864f),
            new Vector3(18.847363f, 16.56193f, -118.177895f),
            new Vector3(23.881632f, 17.297527f, -115.27069f),
            new Vector3(20.223291f, 12.006892f, -140.63441f),
            new Vector3(24.180252f, 13.485305f, -136.15556f),
            new Vector3(26.972084f, 12.410745f, -140.91699f),
            new Vector3(42.34155f, 16.02786f, -130.52852f),
            new Vector3(54.58406f, 18.172066f, -133.4542f)
        };

        public static readonly Vector3[] PennyBun = new Vector3[18]
        {
            new Vector3(175.89377f, 25.673292f, 55.985367f),
            new Vector3(180.02457f, 25.892359f, 60.441353f),
            new Vector3(187.69588f, 25.622156f, 55.114876f),
            new Vector3(184.02898f, 25.416122f, 44.353683f),
            new Vector3(194.9093f, 25.936949f, 38.572845f),
            new Vector3(175.02467f, 24.79388f, 31.811365f),
            new Vector3(202.54823f, 23.430618f, 21.530901f),
            new Vector3(190.92455f, 23.742212f, 21.381432f),
            new Vector3(184.34244f, 24.174671f, 16.652308f),
            new Vector3(196.90108f, 18.009937f, -9.080605f),
            new Vector3(173.62228f, 22.614656f, -11.601334f),
            new Vector3(178.25809f, 22.734026f, -18.766537f),
            new Vector3(187.413f, 18.540379f, -66.385445f),
            new Vector3(181.68016f, 18.743748f, -68.22398f),
            new Vector3(168.4952f, 20.419428f, -63.465252f),
            new Vector3(188.5058f, 21.651823f, -77.76804f),
            new Vector3(178.90808f, 23.501719f, -91.76882f),
            new Vector3(160.16594f, 25.659351f, -84.82663f)
        };

        /// <summary>All five mushroom species, concatenated (used for "All Mushrooms").</summary>
        public static readonly Vector3[] AllMushrooms = Concat(BlackTruffle, ButtonMushroom, OysterMushroom, Shiitake, PennyBun);

        private static Vector3[] Concat(params Vector3[][] tables)
        {
            int total = 0;
            for (int t = 0; t < tables.Length; t++) total += tables[t].Length;
            Vector3[] result = new Vector3[total];
            int n = 0;
            for (int t = 0; t < tables.Length; t++)
            {
                for (int i = 0; i < tables[t].Length; i++) result[n++] = tables[t][i];
            }
            return result;
        }
    }
}
