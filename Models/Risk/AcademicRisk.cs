
using AcademicAdvisingProject.Models.Academic;
using AcademicAdvisingProject.Models.Advising;
using AcademicAdvisingProject.Models.IdentityAndAccess;

namespace AcademicAdvising.Api.Domain.Risk;

public sealed class AcademicRisk
{
    public long RiskId { get; set; }
    public int StudentId { get; set; }
    public int SemesterId { get; set; }
    public required string RiskType { get; set; }
    public string? ScopeKey { get; set; }
    public required string Severity { get; set; }
    public required string Status { get; set; }
    public string? MetricName { get; set; }
    public decimal? MetricValue { get; set; }
    public DateTime DetectedAt { get; set; }
    public string? ReasonText { get; set; }
    public string? RecommendedNextStep { get; set; }
    public long FirstDetectedRunId { get; set; }
    public long LastEvaluatedRunId { get; set; }
    public byte OccurrenceCount { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public Student Student { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ICollection<AcademicWarning> Warnings { get; set; } = new List<AcademicWarning>();
    public ICollection<ImprovementPlan> ImprovementPlans { get; set; } = new List<ImprovementPlan>();
    public ICollection<AdvisingMeeting> AdvisingMeetings { get; set; } = new List<AdvisingMeeting>();
    public RiskDetectionRun FirstDetectedRun { get; set; } = null!;
    public RiskDetectionRun LastEvaluatedRun { get; set; } = null!;
    public ICollection<AdvisorRecommendation> AdvisorRecommendations { get; set; } = new List<AdvisorRecommendation>();
}
