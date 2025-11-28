using System.Text.RegularExpressions;
using UaiDasTpRegex.Core.Models;

namespace UaiDasTpRegex.Core.Services;

public interface ISearchReplaceService
{
    SearchResult FindOccurrences(string text, string searchWord, bool caseSensitive, bool wholeWord);
    ReplaceResult ReplaceAll(string text, string searchWord, string replaceWord, bool caseSensitive, bool wholeWord);
}

public sealed class SearchReplaceService : ISearchReplaceService
{
    public SearchResult FindOccurrences(string text, string searchWord, bool caseSensitive, bool wholeWord)
    {
        SearchResult result;

        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(searchWord))
        {
            result = new SearchResult(0, text ?? string.Empty);
        }
        else
        {
            var pattern = BuildPattern(searchWord, wholeWord);
            var options = caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            var matches = Regex.Matches(text, pattern, options);
            
            result = new SearchResult(matches.Count, text);
        }
        
        return result;
    }

    public ReplaceResult ReplaceAll(string text, string searchWord, string replaceWord, bool caseSensitive, bool wholeWord)
    {
        ReplaceResult result;

        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(searchWord))
        {
            result = new ReplaceResult(0, text ?? string.Empty);
        }
        else
        {
            var pattern = BuildPattern(searchWord, wholeWord);
            var options = caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            
            var matches = Regex.Matches(text, pattern, options);
            var modifiedText = Regex.Replace(text, pattern, replaceWord ?? string.Empty, options);
            
            result = new ReplaceResult(matches.Count, modifiedText);
        }
        
        return result;
    }

    private static string BuildPattern(string searchWord, bool wholeWord)
    {
        var escapedWord = Regex.Escape(searchWord);
        var pattern = wholeWord ? $@"\b{escapedWord}\b" : escapedWord;
        
        return pattern;
    }
}
