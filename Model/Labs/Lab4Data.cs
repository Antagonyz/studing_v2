namespace studing.Model.Labs
{
    public class Lab4Data
    {
        public List<Lab4VahRow> VahRows { get; set; } = new();
        public Lab4Step2Data Step2 { get; set; } = new();
    }

    public class Lab4VahRow
    {
        public float I { get; set; }   // 10,20,...,80 мА
        public float UNe1 { get; set; }
        public float UNe2 { get; set; }
        public float UR { get; set; }
    }

    public class Lab4Step2Data
    {
        // строка "Опыт"
        public float U_Exp { get; set; }
        public float U1_Exp { get; set; }
        public float U2_Exp { get; set; }
        public float I1_Exp { get; set; }
        public float I2_Exp { get; set; }
        public float I3_Exp { get; set; }

        // строка "Графический расчет"
        public float U_Graph { get; set; }
        public float U1_Graph { get; set; }
        public float U2_Graph { get; set; }
        public float I1_Graph { get; set; }
        public float I2_Graph { get; set; }
        public float I3_Graph { get; set; }
    }
}