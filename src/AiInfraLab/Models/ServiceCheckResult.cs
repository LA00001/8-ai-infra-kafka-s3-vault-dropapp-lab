namespace AiInfraLab.Models;

public sealed record ServiceCheckResult(string Component, bool Ok, string Details);
