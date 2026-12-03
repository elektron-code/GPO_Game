using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Строит разговор по характеру персонажа и состоянию мира. Темы выбираются взвешенной выборкой без возвращения,
/// тон реплик определяется чертами характера с поправкой на погоду и время суток, текст раскрывается грамматикой.
/// </summary>
public static class DialogueGenerator
{
    public const string GreetingId = "greeting";
    public const string FarewellId = "farewell";
    public const string QuestAcceptedId = "quest_accepted";
    public const string QuestDeclinedId = "quest_declined";
    public const string QuestTopic = "quest";

    private const float GreedyThreshold = 0.66f;
    private const float FriendlyThreshold = 0.66f;
    private const float GrumpyThreshold = 0.33f;

    /// <summary>
    /// Один и тот же персонаж в один и тот же день с тем же номером разговора скажет то же самое.
    /// </summary>
    public static DialogueGraph Generate(NpcProfile npc, DialogueContext context, StochasticGrammar grammar,
        int conversationIndex, QuestBase offeredQuest = null)
    {
        var random = new System.Random(Hash(npc.Seed, context.Day, conversationIndex));
        HashSet<string> tags = BuildTags(npc, context);
        var variables = new Dictionary<string, string>
        {
            ["name"] = npc.Name,
            ["job"] = npc.JobTitle,
            ["quest"] = offeredQuest != null ? offeredQuest.QuestDescription : string.Empty
        };

        string Say(string symbol) => grammar.Expand(symbol, random, tags, variables);

        List<string> topics = PickTopics(npc, context, random, offeredQuest != null);
        var graph = new DialogueGraph { StartId = GreetingId, Npc = npc, Quest = offeredQuest };

        var greeting = new DialogueNode { Id = GreetingId, Line = Say("greeting") };
        foreach (string topic in topics) greeting.Choices.Add(AskChoice(topic, Say));
        greeting.Choices.Add(FarewellChoice(Say));
        graph.Add(greeting);

        foreach (string topic in topics)
        {
            string line = Say("topic_" + topic);
            var node = new DialogueNode { Id = TopicId(topic) };

            if (topic == QuestTopic)
            {
                node.Line = line;
                node.Choices.Add(new DialogueChoice { Text = Say("ask_accept"), NextNodeId = QuestAcceptedId, Action = DialogueAction.AcceptQuest });
                node.Choices.Add(new DialogueChoice { Text = Say("ask_decline"), NextNodeId = QuestDeclinedId });
            }
            else
            {
                AddFollowUp(node, line, topics, topic, Say);
            }
            graph.Add(node);
        }

        if (offeredQuest != null)
        {
            var accepted = new DialogueNode { Id = QuestAcceptedId, Line = Say("quest_accepted") };
            accepted.Choices.Add(FarewellChoice(Say));
            graph.Add(accepted);

            var declined = new DialogueNode { Id = QuestDeclinedId };
            AddFollowUp(declined, Say("quest_declined"), topics, QuestTopic, Say);
            graph.Add(declined);
        }

        graph.Add(new DialogueNode { Id = FarewellId, Line = Say("farewell") });
        return graph;
    }

    private static void AddFollowUp(DialogueNode node, string line, List<string> topics, string exceptTopic, System.Func<string, string> say)
    {
        bool hasOthers = false;
        foreach (string topic in topics)
        {
            if (topic == exceptTopic) continue;
            node.Choices.Add(AskChoice(topic, say));
            hasOthers = true;
        }

        node.Line = hasOthers ? line + " " + say("hub") : line;
        node.Choices.Add(FarewellChoice(say));
    }

    private static DialogueChoice AskChoice(string topic, System.Func<string, string> say)
    {
        return new DialogueChoice { Text = say("ask_" + topic), NextNodeId = TopicId(topic) };
    }

    private static DialogueChoice FarewellChoice(System.Func<string, string> say)
    {
        return new DialogueChoice { Text = say("ask_farewell"), NextNodeId = FarewellId };
    }

    private static string TopicId(string topic) => "topic_" + topic;

    private static HashSet<string> BuildTags(NpcProfile npc, DialogueContext context)
    {
        var tags = new HashSet<string>
        {
            npc.Role.ToString().ToLowerInvariant(),
            context.Phase.ToString().ToLowerInvariant(),
            context.Weather.ToString().ToLowerInvariant(),
            Tone(npc, context)
        };

        if (npc.IsFemale) tags.Add(StochasticGrammar.FemaleTag);
        if (npc.Greed >= GreedyThreshold) tags.Add("greedy");
        return tags;
    }

    private static string Tone(NpcProfile npc, DialogueContext context)
    {
        float mood = npc.Friendliness;

        switch (context.Weather)
        {
            case WeatherKind.Clear: mood += 0.1f; break;
            case WeatherKind.Rain:
            case WeatherKind.Snow: mood -= 0.05f; break;
            case WeatherKind.Storm: mood -= 0.1f; break;
        }

        if (context.Phase == DayPhase.Night) mood -= 0.1f;
        if (context.Phase == DayPhase.Morning) mood += 0.05f;

        if (mood >= FriendlyThreshold) return "friendly";
        if (mood < GrumpyThreshold) return "grumpy";
        return "neutral";
    }

    private static List<string> PickTopics(NpcProfile npc, DialogueContext context, System.Random random, bool hasQuest)
    {
        var weights = new Dictionary<string, float>
        {
            ["weather"] = (context.Weather != WeatherKind.Clear ? 2.5f : 0.8f) * (0.5f + npc.Talkativeness),
            ["rumors"] = 0.5f + 2f * npc.Curiosity,
            ["job"] = 1.2f,
            ["smalltalk"] = 0.4f + 1.5f * npc.Talkativeness,
            ["self"] = 0.3f + npc.Friendliness
        };

        int count = Mathf.Clamp(2 + Mathf.RoundToInt(npc.Talkativeness * 2f), 2, 4);
        var picked = new List<string>();

        if (hasQuest)
        {
            picked.Add(QuestTopic);
            count--;
        }

        for (int i = 0; i < count && weights.Count > 0; i++)
        {
            string topic = PickWeighted(weights, random);
            picked.Add(topic);
            weights.Remove(topic);
        }
        return picked;
    }

    private static string PickWeighted(Dictionary<string, float> weights, System.Random random)
    {
        float total = 0f;
        foreach (float weight in weights.Values) total += weight;

        float roll = (float)random.NextDouble() * total;
        string last = null;
        foreach (var pair in weights)
        {
            last = pair.Key;
            roll -= pair.Value;
            if (roll <= 0f) return pair.Key;
        }
        return last;
    }

    private static int Hash(int npcSeed, int day, int conversation)
    {
        unchecked
        {
            return npcSeed * 73856093 ^ day * 19349663 ^ conversation * 83492791;
        }
    }
}
