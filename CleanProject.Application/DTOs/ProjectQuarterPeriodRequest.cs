namespace CleanProject.Application.DTOs;

public record ProjectQuarterPeriodRequest(
    int ProjectID,
    DateTime? Y1Q1Start, DateTime? Y1Q1End,
    DateTime? Y1Q2Start, DateTime? Y1Q2End,
    DateTime? Y1Q3Start, DateTime? Y1Q3End,
    DateTime? Y1Q4Start, DateTime? Y1Q4End,
    DateTime? Y2Q1Start, DateTime? Y2Q1End,
    DateTime? Y2Q2Start, DateTime? Y2Q2End,
    DateTime? Y2Q3Start, DateTime? Y2Q3End,
    DateTime? Y2Q4Start, DateTime? Y2Q4End,
    DateTime? Y3Q1Start, DateTime? Y3Q1End,
    DateTime? Y3Q2Start, DateTime? Y3Q2End,
    DateTime? Y3Q3Start, DateTime? Y3Q3End,
    DateTime? Y3Q4Start, DateTime? Y3Q4End
);
