using System.Text.RegularExpressions;
using UaiDasTpRegex.Core.Models;

namespace UaiDasTpRegex.Core.Services;

public interface IPatternMatcherService
{
    MatchResult FindMatches(string pattern, string input);
}

public sealed class PatternMatcherService : IPatternMatcherService
{
    public MatchResult FindMatches(string pattern, string input)
    {
        MatchResult result;

        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(pattern))
        {
            result = new MatchResult(0, []);
        }
        else
        {
            var matchList = Regex.Matches(input, pattern)
                .Select(m => m.Value)
                .ToList();

            result = new MatchResult(matchList.Count, matchList);
        }

        return result;
    }
}
