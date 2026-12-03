using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

/// <summary>
/// Вариант раскрытия символа: шаблон, вес и условия по тегам.
/// </summary>
public class GrammarProduction
{
    public string Template;
    public float Weight = 1f;
    public string[] Require;
    public string[] Forbid;
    public string[] Prefer;
}

/// <summary>
/// Стохастическая контекстно-свободная грамматика с условиями.
/// В шаблоне #символ# раскрывается рекурсивно, {переменная} подставляется из словаря,
/// {g:он/она} выбирает форму по роду персонажа (тег female).
/// </summary>
public class StochasticGrammar
{
    public const string FemaleTag = "female";
    private const float PreferBoost = 3f;

    private static readonly Regex SymbolPattern = new Regex(@"#(\w+)#");
    private static readonly Regex VariablePattern = new Regex(@"\{(\w+)\}");
    private static readonly Regex GenderPattern = new Regex(@"\{g:([^/}]+)/([^}]+)\}");

    private readonly Dictionary<string, List<GrammarProduction>> _rules = new Dictionary<string, List<GrammarProduction>>();

    /// <summary>
    /// Добавляет вариант символа. Теги в require, forbid и prefer перечисляются через запятую:
    /// вариант подходит, если есть все require и нет ни одного forbid, а каждый совпавший prefer утраивает вес.
    /// </summary>
    public StochasticGrammar Add(string symbol, string template, float weight = 1f,
        string require = null, string forbid = null, string prefer = null)
    {
        if (!_rules.TryGetValue(symbol, out var productions))
        {
            productions = new List<GrammarProduction>();
            _rules[symbol] = productions;
        }

        productions.Add(new GrammarProduction
        {
            Template = template,
            Weight = weight,
            Require = Split(require),
            Forbid = Split(forbid),
            Prefer = Split(prefer)
        });
        return this;
    }

    public bool HasSymbol(string symbol) => _rules.ContainsKey(symbol);

    /// <summary>
    /// Раскрывает символ в готовый текст. Рекурсия ограничена maxDepth, чтобы правила не зацикливались.
    /// </summary>
    public string Expand(string symbol, System.Random random, ISet<string> tags,
        IDictionary<string, string> variables, int maxDepth = 8)
    {
        string text = ExpandSymbol(symbol, random, tags, 0, maxDepth);

        text = GenderPattern.Replace(text, match => tags.Contains(FemaleTag) ? match.Groups[2].Value : match.Groups[1].Value);
        text = VariablePattern.Replace(text, match =>
            variables != null && variables.TryGetValue(match.Groups[1].Value, out string value) ? value : match.Value);

        return Polish(text);
    }

    private string ExpandSymbol(string symbol, System.Random random, ISet<string> tags, int depth, int maxDepth)
    {
        if (depth > maxDepth || !_rules.TryGetValue(symbol, out var productions)) return string.Empty;

        GrammarProduction production = Pick(productions, random, tags);
        if (production == null) return string.Empty;

        return SymbolPattern.Replace(production.Template,
            match => ExpandSymbol(match.Groups[1].Value, random, tags, depth + 1, maxDepth));
    }

    private static GrammarProduction Pick(List<GrammarProduction> productions, System.Random random, ISet<string> tags)
    {
        var weights = new float[productions.Count];
        float total = 0f;

        for (int i = 0; i < productions.Count; i++)
        {
            weights[i] = EffectiveWeight(productions[i], tags);
            total += weights[i];
        }
        if (total <= 0f) return null;

        float roll = (float)random.NextDouble() * total;
        for (int i = 0; i < productions.Count; i++)
        {
            roll -= weights[i];
            if (roll <= 0f && weights[i] > 0f) return productions[i];
        }
        return productions.LastOrDefault(production => EffectiveWeight(production, tags) > 0f);
    }

    private static float EffectiveWeight(GrammarProduction production, ISet<string> tags)
    {
        if (production.Require != null && !production.Require.All(tags.Contains)) return 0f;
        if (production.Forbid != null && production.Forbid.Any(tags.Contains)) return 0f;

        float weight = production.Weight;
        if (production.Prefer != null)
        {
            foreach (string tag in production.Prefer)
                if (tags.Contains(tag)) weight *= PreferBoost;
        }
        return weight;
    }

    private static string[] Split(string tags)
    {
        if (string.IsNullOrWhiteSpace(tags)) return null;
        return tags.Split(',').Select(tag => tag.Trim()).Where(tag => tag.Length > 0).ToArray();
    }

    private static string Polish(string text)
    {
        text = Regex.Replace(text, @"\s{2,}", " ");
        text = Regex.Replace(text, @"\s+([,.!?…])", "$1").Trim();
        if (text.Length > 0) text = char.ToUpper(text[0]) + text.Substring(1);
        return text;
    }
}
