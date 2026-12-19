using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Controllers;

public abstract class ApiBaseController : ControllerBase
{
    protected int CurrentUserId =>
        int.Parse(User.FindFirstValue("uid") ?? throw new InvalidOperationException("Token tidak memiliki uid."));

    protected string? FileUrl(string? path) =>
        string.IsNullOrWhiteSpace(path) ? null : $"{Request.Scheme}://{Request.Host}/{path}";

    protected static DateTime AsUtc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);

    protected static string FullName(string first, string? last) =>
        string.Join(" ", new[] { first, last }.Where(s => !string.IsNullOrWhiteSpace(s)));
}