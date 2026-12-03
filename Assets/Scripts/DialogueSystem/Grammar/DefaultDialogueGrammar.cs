/// <summary>
/// Набор реплик по умолчанию. Теги: тон (friendly, neutral, grumpy), время суток (morning, day, evening, night),
/// погода (clear, cloudy, rain, storm, fog, snow), роль (villager, merchant, guard, elder, innkeeper, blacksmith),
/// черта greedy и пол female.
/// </summary>
public static class DefaultDialogueGrammar
{
    public static StochasticGrammar Create()
    {
        var grammar = new StochasticGrammar();

        AddGreetings(grammar);
        AddPlayerLines(grammar);
        AddTopics(grammar);
        AddFarewells(grammar);
        return grammar;
    }

    private static void AddGreetings(StochasticGrammar g)
    {
        g.Add("hello", "Доброе утро", require: "morning");
        g.Add("hello", "Добрый день", require: "day");
        g.Add("hello", "Добрый вечер", require: "evening");
        g.Add("hello", "Доброй ночи", require: "night");

        g.Add("greeting", "#hello#, путник! Я {name}, {job}. #greetTail#", forbid: "grumpy", prefer: "friendly");
        g.Add("greeting", "#hello#. Меня зовут {name}. #greetTail#", require: "neutral");
        g.Add("greeting", "А, ещё один путник... Я {name}, {job}. #greetTail#", require: "grumpy");
        g.Add("greeting", "Тише! Ночью лучше не шуметь. Я {name}. #greetTail#", require: "night");
        g.Add("greeting", "Стой! Я {name}, {job}. Назови себя — и проходи.", weight: 3f, require: "guard");
        g.Add("greeting", "#hello#! Я {name}, {job}. Лучшие товары в округе — у меня!", weight: 3f, require: "merchant", forbid: "grumpy");
        g.Add("greeting", "#hello#, добро пожаловать! Я {name}, {job}. Присаживайся, места хватит.", weight: 3f, require: "innkeeper", forbid: "grumpy");
        g.Add("greeting", "Здравствуй. Я {name}, {job} этой деревни. #greetTail#", weight: 3f, require: "elder");
        g.Add("greeting", "Хм? Кузнечное дело не для праздных разговоров. Я {name}.", weight: 3f, require: "blacksmith", prefer: "grumpy");

        g.Add("greetTail", "Чем могу помочь?");
        g.Add("greetTail", "Что привело тебя сюда?");
        g.Add("greetTail", "Не часто у нас бывают гости — рассказывай!", require: "friendly");
        g.Add("greetTail", "Слушаю тебя.", require: "neutral");
        g.Add("greetTail", "Говори быстрее, у меня дела.", require: "grumpy");

        g.Add("hub", "О чём ещё поговорим?", forbid: "grumpy");
        g.Add("hub", "Спрашивай, не стесняйся.", require: "friendly");
        g.Add("hub", "Ну, что ещё?", require: "grumpy");
    }

    private static void AddPlayerLines(StochasticGrammar g)
    {
        g.Add("ask_weather", "Что скажешь о погоде?");
        g.Add("ask_weather", "Какая нынче погода?");

        g.Add("ask_rumors", "Какие новости в округе?");
        g.Add("ask_rumors", "Не слышал ничего интересного?");

        g.Add("ask_job", "Расскажи о своей работе.");
        g.Add("ask_job", "Как идут дела?");

        g.Add("ask_smalltalk", "Как жизнь?");
        g.Add("ask_smalltalk", "Что нового?");

        g.Add("ask_self", "Расскажи о себе.");
        g.Add("ask_self", "Давно ты здесь живёшь?");

        g.Add("ask_quest", "Не нужна ли тебе помощь?");
        g.Add("ask_quest", "Есть для меня поручение?");

        g.Add("ask_farewell", "Мне пора.");
        g.Add("ask_farewell", "Прощай.");

        g.Add("ask_accept", "Я возьмусь за это.");
        g.Add("ask_accept", "Хорошо, помогу.");

        g.Add("ask_decline", "Пожалуй, в другой раз.");
        g.Add("ask_decline", "Это не для меня.");
    }

    private static void AddTopics(StochasticGrammar g)
    {
        g.Add("topic_weather", "Погода отличная, #clearTail#.", require: "clear");
        g.Add("topic_weather", "Небо хмурится. #cloudTail#", require: "cloudy");
        g.Add("topic_weather", "Льёт как из ведра. #rainTail#", require: "rain");
        g.Add("topic_weather", "Гроза! Лучше не стой на открытом месте.", require: "storm");
        g.Add("topic_weather", "Туман такой, что своей руки не видно. Держись дороги.", require: "fog");
        g.Add("topic_weather", "Снег пошёл. #snowTail#", require: "snow");
        g.Add("topic_weather", "Погода как погода. Не о чем тут говорить.", weight: 0.7f, require: "grumpy");

        g.Add("clearTail", "грех жаловаться");
        g.Add("clearTail", "самое время для работы");
        g.Add("cloudTail", "Но дождя пока нет.");
        g.Add("cloudTail", "Может, к вечеру разгонит.");
        g.Add("rainTail", "Поля напоятся — и то хорошо.");
        g.Add("rainTail", "Дороги развезло, будь осторожен.");
        g.Add("snowTail", "Дети рады, а мне дрова таскать.");
        g.Add("snowTail", "Скоро все тропы заметёт.");

        g.Add("topic_rumors", "Говорят, #rumor#.", forbid: "grumpy");
        g.Add("topic_rumors", "Слышал, #rumor#. Только ты не болтай!", require: "friendly");
        g.Add("topic_rumors", "Я что, сплетник? Ладно: #rumor#.", require: "grumpy");

        g.Add("rumor", "в лесу видели волков");
        g.Add("rumor", "дорога на север стала небезопасной");
        g.Add("rumor", "староста собирается ввести новые налоги");
        g.Add("rumor", "у реки нашли странные следы");
        g.Add("rumor", "торговцы жалуются на разбойников");
        g.Add("rumor", "по ночам за деревней слышен вой");
        g.Add("rumor", "в старой шахте завелась нечисть");
        g.Add("rumor", "на заставе видели чужаков", require: "guard");
        g.Add("rumor", "цены на зерно снова растут", require: "merchant");
        g.Add("rumor", "в таверне ночью кто-то шумел до рассвета", require: "innkeeper");

        g.Add("topic_job", "Работаю в поле. Жизнь простая, но честная.", require: "villager");
        g.Add("topic_job", "Торгую чем придётся. На дорогах неспокойно, но выгода того стоит.", require: "merchant");
        g.Add("topic_job", "Дела идут, но звонкой монеты всегда мало.", require: "merchant", prefer: "greedy");
        g.Add("topic_job", "Слежу за порядком. Чужаков у ворот проверяю лично.", require: "guard");
        g.Add("topic_job", "Забочусь о деревне, как умею. Забот всегда больше, чем рук.", require: "elder");
        g.Add("topic_job", "Принимаю путников и кормлю голодных. Хлопот хватает.", require: "innkeeper");
        g.Add("topic_job", "Кую подковы да топоры. Работы всегда хватает.", require: "blacksmith");
        g.Add("topic_job", "Работаю. А что ещё делать?", weight: 0.6f, require: "grumpy");

        g.Add("topic_smalltalk", "Живём потихоньку.");
        g.Add("topic_smalltalk", "Грех жаловаться.");
        g.Add("topic_smalltalk", "Дети нынче шумные, зато весело.", require: "friendly");
        g.Add("topic_smalltalk", "Всё как всегда. Ничего не меняется.", require: "grumpy");

        g.Add("topic_self", "Я {g:родился/родилась} в этих краях и никуда не собираюсь.");
        g.Add("topic_self", "Я {g:повидал/повидала} немало, но дома лучше.");
        g.Add("topic_self", "Давно здесь живу и пока не жалею.");

        g.Add("topic_quest", "Знаешь, мне как раз нужна помощь. {quest}", forbid: "friendly,grumpy");
        g.Add("topic_quest", "О, ты как раз вовремя! {quest}", require: "friendly");
        g.Add("topic_quest", "Раз уж спросил... {quest}", require: "grumpy");

        g.Add("quest_accepted", "Спасибо! Буду ждать.", forbid: "grumpy");
        g.Add("quest_accepted", "Отлично. Не подведи.", require: "grumpy");

        g.Add("quest_declined", "Как знаешь. Если передумаешь — я здесь.", forbid: "grumpy");
        g.Add("quest_declined", "Не хочешь — не надо.", require: "grumpy");
    }

    private static void AddFarewells(StochasticGrammar g)
    {
        g.Add("farewell", "Удачи в пути! Заходи ещё.", require: "friendly");
        g.Add("farewell", "До встречи.", require: "neutral");
        g.Add("farewell", "Иди уже.", require: "grumpy");
        g.Add("farewell", "Будь осторожен в темноте.", weight: 3f, require: "night", forbid: "grumpy");
        g.Add("farewell", "Не промокни по дороге.", require: "rain", forbid: "grumpy");
    }
}
