namespace AcademicAdvisingProject.Models.Academic
{
    public class AssessmentComponent
    {
        public string ComponentCode { get; set; }
        public string NameAr { get; set; }
        public decimal? MaxScoreTheory { get; set; }
        public decimal? MaxScorePractical { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }  

    }
}
