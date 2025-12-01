using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Timers;

class Program
{
    private static readonly string token = "8330905928:AAFHcyQzUGxRFYL6xhf5Ckdm-FQlvH4vSQw";
    private static readonly string apiUrl = $"https://api.telegram.org/bot{token}/";
    private static int lastUpdateId = 0;

    // Базы данных для команд
    private static readonly List<string> facts = new List<string>
    {
        "Ханс Кристиан Андерсен не мог грамотно написать практически ни одного слова.",
        "Самый большой динозавр из когда-либо обнаруженных достигал в длину более тридцати метров и весил более восьмидесяти тонн.",
        "Ночью Млечный путь выглядит как вытянутое туманное облако, состоящее из более чем двухсот миллиардов звёзд.",
        "Земля - единственная планета солнечной системы, которую не назвали в честь бога.",
        "Продолжительность первого выхода в космос Леоновым составила двенадцать минут.",
        "В молодости черноморские окуни в основном самки, но уже к пяти годам они радикально меняют пол.",
        "Во время второй мировой войны первая бомба, сброшенная на Берлин, убила единственного слона в Берлинском зоопарке.",
        "Почти тридцать процентов женщин, узнав, что выиграли в лотерею, прячут выигрышный билет в лифчик.",
        "С ноября тысяча девятьсот сорок первого года в Советском Союзе был налог на бездетность. Он составлял шесть процентов от всей зарплаты.",
     "В среднем одинокие мужчины на два с половиной сантиметра ниже ростом, чем женатые.",
     "Ежедневная двадцатиминутная прогулка сжигает около трех килограмм жира в год.",
        "В ходе массового опроса секретарш, проведенного американскими социальными психологами, девяносто два процента респонденток заявили, что они 'не прочь завести роман' со своим шефом.",
        "Автором электрического стула был простой дантист.",
        "Длина всех кровеносных сосудов человеческого тела — около девяносто шести тысяч километров.",
        "Ушная сера необходима для здоровья ушей.",
        "За всю историю регистрации температуры в России самой холодной зимой была зима тысяча семьсот сорокового года.",
        "Три самые богатые семьи в мире имеют больше активов, чем сорок восемь беднейших стран.",
        "Человек — единственное животное, которое плачет из-за эмоций.",
        "Во время полета в самолете скорость роста волос у человека удваивается.",
        "Одиннадцать процентов людей на земле левши.",
        "Люди теряют около шестиста тысяч частиц кожи каждый час.",
        "В городе Крескилл в Нью-Джерси все коты и кошки должны носить три колокольчика, чтобы птицы всегда знали об их расположении.",
        "За среднестатистическую жизнь сердце делает три миллиарда триста миллионов ударов.",
        "Тонкая кишка человека имеет длину порядка двух с половиной метров.",
        "Игрушка йо-йо появилась в шеснадцатом веке на Филиппинах в качестве оружия.",
        "Юлий Цезарь носил лавровый венок, чтобы скрыть начинающуюся лысину.",
        "Человеческий волос толще мыльной пленки примерно в пять тысяч раз.",
        "Луна легче Земли в восемьдесят раз.",
        "Вольфганг Моцарт, один раз прослушав в Ватикане многоголосое духовное сочинение Аллегри, за ночь записал точную копию произведения.",
        "Виноград взрывается в микроволновой печи.",
        "В городе Тегази в Сахаре встречаются дома со стенами из каменной соли. Это одно из самых сухих мест на Земле.",
        "В Англии наезд на собаку наказывается строже, чем наезд на человека.",
        "До 18-ого века у России не было флага.",
        "Древние египтяне использовали тени для глаз, чтобы уберечься от конъюнктивита и трахомы.",
        "После того как Александр Македонский завез из одного своего индийского похода в Грецию тростниковый сахар, его сразу же начали называть 'индийской солью'.",
        "У блондинов больше волос.",
        "Египетские пирамиды были такими же древними для жителей Древнего Рима, как для нас сегодня, сама Римская Империя.",
        "На создание песни 'Я морж' Джона Леннона вдохновили звуки полицейской сирены.",
        "Кость в пять раз прочнее стали.",
        "Парасомния — термин, обозначающий неестественные движения во время сна. Некоторые люди даже совершали преступление из-за парасомнии, включая вождение во сне и даже убийство.",
        "У жирафа и человека одинаковое количество шейных позвонков.",
        "В среднем человек за всю жизнь тратит на поцелуи 2 недели.",
        "Самая опасная работа в США – ловля крабов на Аляске.",
        "Великий Леонардо да Винчи является создателем ножниц.",
        "До того, как получить название 'Лондон', британская столица успела побыть Лондониумом, Люденвиком и Люденбургом.",
       " Библия – книга, которую чаще всего воруют в американских магазинах.",
        "Последнее извержение японского вулкана Фудзияма произошло в 1707 году.",
        "Глаза у осла размещены таким образом, что в поле его зрения всегда находятся все 4 ноги.",
        "В 1991 году в Канаде на бетонном постаменте был установлен памятник топору. Вес монумента составил 7 тонн.",
        "В среднем люди самого маленького роста – японцы.",
        "Ежедневно жители США съедают 18 гектаров пиццы.",
        "В 1811 и 1812 годах три землетрясения, измеряющие приблизительно в 8 баллов по шкале Рихтера, заставил реку Миссисипи течь назад.",
        "Рисунок поверхности носа кошки уникален, как отпечаток пальца у человека.",
        "Улитки могут спать три года, не употребляя никакой пищи.",
        "Человек по имени Чарльз Осборн безостановочно икал шестьдесят девять лет.",
        "Когда под китайским городом Таншань сдвинулись литосферные плиты, 90% его зданий рухнуло за несколько секунд.",
        "Самым высоким деревом в мире был австралийский эвкалипт. Его высота, зафиксированная в 1872 году, была 132 метра.",
        "В Великобритании нет единого документа конституции.",
       " Гравитационное притяжение Солнца настолько сильно, что даже Плутон, который находится на расстоянии 5 900 000 000 километров от него, все еще остается на его орбите.",
        "Если у одного из однояйцевых близнецов не хватает того или иного зуба, как правило, такой же зуб отсутствует и у другого близнеца.",
        "Национальный гимн Греции имеет 158 куплетов.",
        "В ЮАР самый высокий показатель нападений, изнасилований и убийств с применением огнестрельного оружия в мире.",
        "Из двух миллиардов человек, только одному удается дожить до 116 лет.",
        "Солнечный свет достигает Земли за 8 минут, Юпитера — за 40 минут, а чтобы достигнуть границ Солнечной системы, ему требуется 7 часов.",
        "В Антарктиде существует единственная река – Оникс, она течет всего 60 дней в году.",
        "Каждые 27 дней Вы буквально меняете кожу.",
        "Упавший на спину баран не сможет перевернуться.",
        "Кашель - взрывной заряд воздуха, который движется со скоростью до 60 миль/ч.",
        "Хищные животные не поедают других животных, пораженных ударом молнии.",
        "Поют только соловьи-самцы, выражая тем самым преданность и любовь своей подруге, которая, как правило, сидит где-нибудь поблизости, не подавая голоса.",
        "Дети, которых вскармливают грудью, вырастают более худыми по сравнению с теми, кто рос на искусственном питании.",
        "Мозг неандертальца был больше, чем у нас с вами.",
        "В Гамбурге есть детский сад для мужчин.",
        "Человеческий организм производит и убивает 15 миллионов красных кровяных телец в секунду.",
        "Воинская честь ни в одной стране не отдается левой рукой.",
        "Для работы мозгу требуется столько же энергии, сколько 10-ваттной лампочке.",
        "У израильского царя Соломона было около 700 жен и еще 300 наложниц.",
        "Самая короткая война в истории – между Англией и Занзибаром, продолжалась всего 38 минут.",
        "Без головы таракан может жить еще 2 недели!",
        "Жирафу нужно всего 2 часа сна в день, тогда как коричневой летучей мыши - 20 часов в день.",
        "Мужское сердце бьется медленнее, чем женское.",
        "Крыса может упасть с пятиэтажного здания без каких-либо повреждений.",
        "Волос человека практически не поддается разрушению.",
        "Каждый год Солнце 'теряет' 360 миллионов тонн.",
         "Великий Леонардо да Винчи покупал на рынке животных в клетках, чтобы отпускать их на свободу.",
        "Футбольный стадион Уэмбли в Англии создан только для игр, тренировки на нем запрещены.",
        "Самое короткое расстояние от России до Америки — 4 км.",
        "Однажды профессору-физику Джеку Хезерингтону сообщили, что он не может быть указан единственным автором своей научной работы, так как в ней употребляются слова 'мы' и 'наш'. Тогда он решил не переписывать работу, а добавил в соавторы своего кота.",
        "Первым продуктом, имевшим штрих-код, была жвачка Wrigley.",
        "Аляска — Самый северный, Восточный, И Западный штат во всей Америке. Это также единственная часть континента, входящая в восточное полушарие.",
        "Синий кит - самое крупное млекопитающее, весящее столько же, сколько 23 слона.",
        "Температура крови у рыб Антарктиды может достигать -1,7 градусов Цельсия.",
        "Нервный импульс из мозга движется со скоростью 274 км/ч.",
        "Китайский язык является самым популярным в мире.",
        "Персонаж Дональд Дак был запрещен в Финляндии, потому что он не носит брюки.",
        "Желудку нужно производить новый слой слизи каждые 2 недели, иначе желудок переварит сам себя.",
        "Испания значит 'земля кроликов'.",
        "Одним из древнейших насекомых нашей планеты является обычная муха, возраст найденных окаменелых останков которой оценивается учеными в миллионы и миллионы лет.",
        "Глаз страуса больше, чем его мозг.",
        "Белокурые бороды растут быстрее, чем темные."
    };
    private static readonly List<string> jokes = new List<string>
    {
        "Почему программисты не любят природу?\nВ ней слишком много багов.",
        "Что сказал один бот другому боту?\n'Давай встретимся за файерволом!'",
        "Почему математики не рассказывают анекдоты?\nПотому что все их шутки либо слишком сложные, либо тривиальные.",
        "Как назвать кота, который работает в Microsoft?\nWindows!",
        "Почему скелет не пошел на вечеринку?\nУ него не было тела!",
        "Что говорит бит другому биту?\n'До встречи на другом конце провода!'",
        "Почему книга по математике грустила?\nПотому что у нее было слишком много проблем.",
        "Что сказал Оксиген Диоксигену?\n'Привет, О2, я О, давай объединимся!'",
        "Почему компьютер пошел к врачу?\nУ него был вирус!",
        "Как назвать спящего бульдога?\nБульдозер!"
    };

    private static readonly List<string> tips = new List<string>
    {
        "Техника Помодоро: 25 минут работы, 5 минут отдыха. После 4 циклов - длинный перерыв 15-30 минут.",
        "Правило двух минут: если задача занимает меньше 2 минут - сделайте ее сразу.",
        "Используйте активное вспоминание: после чтения закройте книгу и попробуйте воспроизвести материал.",
        "Делайте заметки от руки - это улучшает запоминание на 30%.",
        "Лучшее время для сложных задач - утро, когда уровень энергии максимален.",
        "Пейте воду каждые 45 минут - обезвоживание снижает концентрацию.",
        "15-минутная прогулка улучшает креативность на 60%.",
        "Отключайте уведомления во время глубокой работы - каждое прерывание стоит 23 минуты восстановления.",
        "Фоновая музыка без слов (классика, ambient) повышает продуктивность.",
        "Чередуйте темы при изучении - это укрепляет нейронные связи."
    };

    // Валюты для конвертера (курсы приблизительные)
    private static Dictionary<string, CurrencyInfo> currencies = new Dictionary<string, CurrencyInfo>
    {
        {"USD", new CurrencyInfo("Доллар США", "USD", 1.0)},
        {"RUB", new CurrencyInfo("Российский рубль", "RUB", 0.011)},
        {"KZT", new CurrencyInfo("Казахстанский тенге", "KZT", 0.0022)},
        {"EUR", new CurrencyInfo("Евро", "EUR", 1.08)},
        {"GBP", new CurrencyInfo("Фунт стерлингов", "GBP", 1.27)},
        {"CNY", new CurrencyInfo("Китайский юань", "CNY", 0.14)},
        {"JPY", new CurrencyInfo("Японская иена", "JPY", 0.0067)},
        {"TRY", new CurrencyInfo("Турецкая лира", "TRY", 0.031)}
    };

    // Напоминания
    private static Dictionary<long, List<Timer>> userTimers = new Dictionary<long, List<Timer>>();

    // Состояния пользователей для конвертера
    private static Dictionary<long, UserConversionState> userStates = new Dictionary<long, UserConversionState>();

    public class UpdateRequest
    {
        public int offset { get; set; }
        public int limit { get; set; } = 10;
        public int timeout { get; set; } = 30;
    }

    public class Message
    {
        public long chat_id { get; set; }
        public string text { get; set; }
        public object reply_markup { get; set; }
    }

    public class KeyboardButton
    {
        public string text { get; set; }
    }

    public class ReplyKeyboardMarkup
    {
        public List<List<KeyboardButton>> keyboard { get; set; }
        public bool resize_keyboard { get; set; } = true;
        public bool one_time_keyboard { get; set; } = false;
        public bool selective { get; set; } = false;
    }

    public class CurrencyInfo
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public double RateToUSD { get; set; } // Курс к USD

        public CurrencyInfo(string name, string code, double rateToUSD)
        {
            Name = name;
            Code = code;
            RateToUSD = rateToUSD;
        }
    }

    public class UserConversionState
    {
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public double Amount { get; set; }
        public ConversionStep Step { get; set; }
    }

    public enum ConversionStep
    {
        None,
        SelectFrom,
        SelectTo,
        EnterAmount
    }

    static async Task Main()
    {
        Console.Title = "Универсальный Бот с Меню";
        Console.WriteLine("=== Универсальный Бот с Меню ===");
        Console.WriteLine($"Всего фактов: {facts.Count}");
        Console.WriteLine($"Всего шуток: {jokes.Count}");
        Console.WriteLine($"Всего советов: {tips.Count}");
        Console.WriteLine($"Доступных валют: {currencies.Count}");
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("Факт - случайный интересный факт (всего 100!)");
        Console.WriteLine("Шутка - случайная шутка");
        Console.WriteLine("Совет - совет по продуктивности");
        Console.WriteLine("Напоминалка - установить напоминание");
        Console.WriteLine("Конвертер валют - конвертировать валюты");
        Console.WriteLine("===============================\n");

        await GetLastUpdateId();

        while (true)
        {
            await CheckUpdates();
            await Task.Delay(1000);
        }
    }

    static async Task GetLastUpdateId()
    {
        try
        {
            string response = await TelegramApiService.Get(apiUrl + "getUpdates");

            if (response.Contains("\"update_id\""))
            {
                int start = response.LastIndexOf("\"update_id\":") + 12;
                int end = response.IndexOf(',', start);
                string idStr = response.Substring(start, end - start).Trim();
                if (int.TryParse(idStr, out int id))
                {
                    lastUpdateId = id;
                    Console.WriteLine($"✅ Update ID: {lastUpdateId}");
                }
            }
        }
        catch { }
    }

    static async Task CheckUpdates()
    {
        try
        {
            var updateRequest = new UpdateRequest
            {
                offset = lastUpdateId + 1,
                limit = 10,
                timeout = 30
            };

            string response = await TelegramApiService.Post(updateRequest, apiUrl + "getUpdates");

            if (!response.Contains("\"result\":[]"))
            {
                await ProcessMessages(response);
            }
        }
        catch { }
    }

    static async Task ProcessMessages(string response)
    {
        try
        {
            var parts = response.Split(new[] { "\"update_id\":" }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 1; i < parts.Length; i++)
            {
                string block = "\"update_id\":" + parts[i];
                if (i < parts.Length - 1)
                {
                    int next = block.IndexOf("\"update_id\":", 1);
                    if (next > 0) block = block.Substring(0, next);
                }

                try
                {
                    // update_id
                    int idStart = block.IndexOf("\"update_id\":") + 12;
                    int idEnd = block.IndexOf(',', idStart);
                    string idStr = block.Substring(idStart, idEnd - idStart).Trim();
                    int updateId = Convert.ToInt32(idStr);
                    lastUpdateId = updateId;

                    // chat_id
                    int chatStart = block.IndexOf("\"id\":", block.IndexOf("\"chat\":")) + 5;
                    int chatEnd = block.IndexOf(',', chatStart);
                    string chatStr = block.Substring(chatStart, chatEnd - chatStart).Trim();
                    long chatId = Convert.ToInt64(chatStr);

                    // text
                    string text = "";
                    int textStart = block.IndexOf("\"text\":\"");
                    if (textStart > 0)
                    {
                        textStart += 8;
                        int textEnd = block.IndexOf('\"', textStart);
                        text = block.Substring(textStart, textEnd - textStart);
                        text = Regex.Unescape(text);
                    }

                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 👤 {chatId}: {text}");

                    if (!string.IsNullOrEmpty(text))
                    {
                        await HandleCommand(chatId, text);
                    }
                }
                catch { }
            }
        }
        catch { }
    }

    static async Task HandleCommand(long chatId, string text)
    {
        text = text.Trim();
        string textLower = text.ToLower();

        // Если пользователь в процессе конвертации
        if (userStates.ContainsKey(chatId))
        {
            var state = userStates[chatId];

            // Отмена при возврате в меню
            if (textLower == "отмена" || textLower == "назад" || textLower == "меню" ||
                text == "/start" || text == "Главное меню")
            {
                userStates.Remove(chatId);
                await SendMessageWithMenu(chatId,
                    "Конвертация отменена.\nВыберите действие из меню ниже:",
                    GetMainMenuKeyboard());
                return;
            }

            // Шаг 1: Выбор исходной валюты
            if (state.Step == ConversionStep.SelectFrom)
            {
                // Проверяем, выбрал ли пользователь валюту из кнопок или написал код
                string selectedCurrency = null;

                // Проверяем просто текст (USD, RUB и т.д.)
                if (currencies.ContainsKey(text.ToUpper()))
                {
                    selectedCurrency = text.ToUpper();
                }
                // Проверяем по названию валюты
                else
                {
                    foreach (var currency in currencies)
                    {
                        if (currency.Value.Name.ToLower().Contains(textLower) ||
                            textLower.Contains(currency.Value.Code.ToLower()))
                        {
                            selectedCurrency = currency.Key;
                            break;
                        }
                    }
                }

                if (selectedCurrency != null)
                {
                    state.FromCurrency = selectedCurrency;
                    state.Step = ConversionStep.SelectTo;

                    await SendMessageWithMenu(chatId,
                        $"Вы выбрали: {currencies[selectedCurrency].Name}\n\n" +
                        "Теперь выберите валюту, в которую нужно конвертировать:",
                        GetCurrencySelectionKeyboard(selectedCurrency));
                    return;
                }
                else
                {
                    await SendMessageWithMenu(chatId,
                        "Не понял валюту. Выберите из списка:\n" +
                        GetCurrenciesList(),
                        GetCurrencySelectionKeyboard(null));
                    return;
                }
            }

            // Шаг 2: Выбор целевой валюты
            if (state.Step == ConversionStep.SelectTo)
            {
                string selectedCurrency = null;

                if (currencies.ContainsKey(text.ToUpper()))
                {
                    selectedCurrency = text.ToUpper();
                }
                else
                {
                    foreach (var currency in currencies)
                    {
                        if (currency.Value.Name.ToLower().Contains(textLower) ||
                            textLower.Contains(currency.Value.Code.ToLower()))
                        {
                            selectedCurrency = currency.Key;
                            break;
                        }
                    }
                }

                if (selectedCurrency != null)
                {
                    if (selectedCurrency == state.FromCurrency)
                    {
                        await SendMessageWithMenu(chatId,
                            "Нельзя конвертировать в ту же самую валюту. Выберите другую валюту:",
                            GetCurrencySelectionKeyboard(state.FromCurrency));
                        return;
                    }

                    state.ToCurrency = selectedCurrency;
                    state.Step = ConversionStep.EnterAmount;

                    await SendMessageWithMenu(chatId,
                        $"Конвертация: {currencies[state.FromCurrency].Name} → {currencies[selectedCurrency].Name}\n\n" +
                        "Введите сумму для конвертации:\n" +
                        "Пример: 1000 или 50.5\n\n" +
                        "Или напишите 'отмена' для возврата в меню.",
                        new ReplyKeyboardMarkup
                        {
                            keyboard = new List<List<KeyboardButton>>
                            {
                            new List<KeyboardButton>
                            {
                                new KeyboardButton { text = "100" },
                                new KeyboardButton { text = "500" },
                                new KeyboardButton { text = "1000" }
                            },
                            new List<KeyboardButton>
                            {
                                new KeyboardButton { text = "5000" },
                                new KeyboardButton { text = "10000" }
                            },
                            new List<KeyboardButton>
                            {
                                new KeyboardButton { text = "Отмена" }
                            }
                            }
                        });
                    return;
                }
                else
                {
                    await SendMessageWithMenu(chatId,
                        "Не понял валюту. Выберите из списка:",
                        GetCurrencySelectionKeyboard(state.FromCurrency));
                    return;
                }
            }

            // Шаг 3: Ввод суммы
            if (state.Step == ConversionStep.EnterAmount)
            {
                if (textLower == "отмена" || textLower == "назад")
                {
                    userStates.Remove(chatId);
                    await SendMessageWithMenu(chatId,
                        "Конвертация отменена.\nВыберите действие из меню ниже:",
                        GetMainMenuKeyboard());
                    return;
                }

                // Убираем пробелы и заменяем запятую на точку
                string amountText = text.Replace(" ", "").Replace(",", ".");

                if (double.TryParse(amountText, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double amount) && amount > 0)
                {
                    double result = ConvertCurrency(amount, state.FromCurrency, state.ToCurrency);
                    double rate = ConvertCurrency(1, state.FromCurrency, state.ToCurrency);

                    string response = $"Результат конвертации:\n\n";
                    response += $"{amount:N2} {currencies[state.FromCurrency].Name} =\n";
                    response += $"{result:N2} {currencies[state.ToCurrency].Name}\n\n";
                    response += $"Курс: 1 {state.FromCurrency} = {rate:N4} {state.ToCurrency}\n";
                    response += $"Обратный курс: 1 {state.ToCurrency} = {ConvertCurrency(1, state.ToCurrency, state.FromCurrency):N4} {state.FromCurrency}";

                    await SendMessageWithMenu(chatId, response, GetSecondaryMenuKeyboard());

                    userStates.Remove(chatId);
                    return;
                }
                else
                {
                    await SendMessageWithMenu(chatId,
                        "Введите корректную сумму (например: 1000 или 50.5)\n" +
                        "Или напишите 'отмена' для возврата в меню.",
                        new ReplyKeyboardMarkup
                        {
                            keyboard = new List<List<KeyboardButton>>
                            {
                            new List<KeyboardButton>
                            {
                                new KeyboardButton { text = "100" },
                                new KeyboardButton { text = "500" },
                                new KeyboardButton { text = "1000" }
                            },
                            new List<KeyboardButton>
                            {
                                new KeyboardButton { text = "5000" },
                                new KeyboardButton { text = "10000" }
                            },
                            new List<KeyboardButton>
                            {
                                new KeyboardButton { text = "Отмена" }
                            }
                            }
                        });
                    return;
                }
            }
        }

        // Основное меню
        if (textLower == "/start" || textLower == "меню" || textLower == "начать" ||
            text == "Главное меню")
        {
            userStates.Remove(chatId);
            await SendMessageWithMenu(chatId,
                "Привет! Я многофункциональный бот! Меня создала @falsssh\n\n" +
                "Выберите действие из меню ниже:",
                GetMainMenuKeyboard());
            return;
        }

        // Конвертер валют
        if (textLower.Contains("конверт") || textLower.Contains("валют") || textLower.Contains("курс") ||
            text == "Конвертер валют" || textLower == "/convert")
        {
            await StartCurrencyConversion(chatId);
            return;
        }

        // Факт
        if (textLower.Contains("факт") || text == "Факт" || textLower == "/fact")
        {
            await SendRandomFact(chatId);
            return;
        }

        // Шутка
        if (textLower.Contains("шутк") || text == "Шутка" || textLower == "/joke")
        {
            await SendRandomJoke(chatId);
            return;
        }

        // Совет
        if (textLower.Contains("совет") || text == "Совет" || textLower == "/tip")
        {
            await SendRandomTip(chatId);
            return;
        }

        // Напоминалка
        if (textLower.Contains("напомин") || text == "Напоминалка" || textLower.StartsWith("/noti"))
        {
            if (textLower.StartsWith("/noti"))
            {
                await HandleNotification(chatId, text);
            }
            else
            {
                await ShowNotificationMenu(chatId);
            }
            return;
        }

        // Если пользователь ввел код валюты напрямую (USD, RUB, KZT и т.д.)
        if (currencies.ContainsKey(text.ToUpper()))
        {
            userStates[chatId] = new UserConversionState
            {
                Step = ConversionStep.SelectFrom,
                FromCurrency = text.ToUpper()
            };

            await SendMessageWithMenu(chatId,
                $"Вы выбрали: {currencies[text.ToUpper()].Name}\n\n" +
                "Теперь выберите валюту, в которую нужно конвертировать:",
                GetCurrencySelectionKeyboard(text.ToUpper()));
            return;
        }

        // Если ничего не распознали
        await SendMessageWithMenu(chatId,
            "Не понял команду. Выберите действие из меню ниже:",
            GetMainMenuKeyboard());
    }

    static async Task SendRandomFact(long chatId)
    {
        var random = new Random();
        int index = random.Next(facts.Count);
        string fact = facts[index];

        await SendMessageWithMenu(chatId,
            $"Интересный факт #{index + 1}:\n\n{fact}\n\nВсего у меня {facts.Count} интересных фактов!",
            GetSecondaryMenuKeyboard());
    }

    static async Task SendRandomJoke(long chatId)
    {
        var random = new Random();
        int index = random.Next(jokes.Count);
        string joke = jokes[index];

        await SendMessageWithMenu(chatId,
            $"Случайная шутка:\n\n{joke}",
            GetSecondaryMenuKeyboard());
    }

    static async Task SendRandomTip(long chatId)
    {
        var random = new Random();
        int index = random.Next(tips.Count);
        string tip = tips[index];

        await SendMessageWithMenu(chatId,
            $"Совет по продуктивности:\n\n{tip}",
            GetSecondaryMenuKeyboard());
    }

    static async Task StartCurrencyConversion(long chatId)
    {
        userStates[chatId] = new UserConversionState { Step = ConversionStep.SelectFrom };

        await SendMessageWithMenu(chatId,
            "Конвертер валют\n\n" +
            "Выберите валюту, которую хотите конвертировать:\n\n" +
            GetCurrenciesList(),
            GetCurrencySelectionKeyboard(null));
    }

    static string GetCurrenciesList()
    {
        return string.Join("\n", currencies.Select(c => $"• {c.Value.Name} ({c.Value.Code})"));
    }

    static ReplyKeyboardMarkup GetCurrencySelectionKeyboard(string excludeCurrency)
    {
        var buttons = new List<List<KeyboardButton>>();

        // Добавляем все валюты кроме исключенной
        var currencyList = currencies.ToList();
        int count = 0;
        var row = new List<KeyboardButton>();

        foreach (var currency in currencyList)
        {
            if (excludeCurrency != null && currency.Key == excludeCurrency)
                continue;

            row.Add(new KeyboardButton { text = $"{currency.Value.Code}" });
            count++;

            if (count % 4 == 0)
            {
                buttons.Add(row);
                row = new List<KeyboardButton>();
            }
        }

        // Добавляем последнюю строку если остались элементы
        if (row.Count > 0)
        {
            buttons.Add(row);
        }

        // Добавляем кнопку отмены
        buttons.Add(new List<KeyboardButton>
        {
            new KeyboardButton { text = "Отмена" }
        });

        return new ReplyKeyboardMarkup { keyboard = buttons };
    }

    static double ConvertCurrency(double amount, string from, string to)
    {
        if (!currencies.ContainsKey(from) || !currencies.ContainsKey(to))
            return 0;

        // Более реалистичные курсы:
        var rates = new Dictionary<string, double>
        {
            {"USD", 1.0},      // Доллар США
            {"RUB", 0.011},    // 1 RUB = 0.011 USD
            {"KZT", 0.0022},   // 1 KZT = 0.0022 USD
            {"EUR", 1.08},     // 1 EUR = 1.08 USD
            {"GBP", 1.27},     // 1 GBP = 1.27 USD
            {"CNY", 0.14},     // 1 CNY = 0.14 USD
            {"JPY", 0.0067},   // 1 JPY = 0.0067 USD
            {"TRY", 0.031}     // 1 TRY = 0.031 USD
        };

        if (!rates.ContainsKey(from) || !rates.ContainsKey(to))
            return 0;

        // Конвертируем через USD
        double amountInUSD = amount * rates[from];
        double result = amountInUSD / rates[to];

        return Math.Round(result, 2);
    }

    static async Task ShowNotificationMenu(long chatId)
    {
        var keyboard = new ReplyKeyboardMarkup
        {
            keyboard = new List<List<KeyboardButton>>
            {
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "5 мин перерыв" },
                    new KeyboardButton { text = "30 мин работа" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "60 мин звонок" },
                    new KeyboardButton { text = "15 мин вода" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Своя напоминалка" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Главное меню" }
                }
            }
        };

        await SendMessageWithMenu(chatId,
            "Быстрые напоминалки:\n\n" +
            "Или создайте свою в формате:\n" +
            "/noti [минуты] [сообщение]\n\n" +
            "Примеры:\n" +
            "/noti 5 Проверить почту\n" +
            "/noti 30 Сделать перерыв",
            keyboard);
    }

    static async Task HandleNotification(long chatId, string text)
    {
        var parts = text.Split(' ', (char)3);

        if (parts.Length < 3)
        {
            await SendMessageWithMenu(chatId,
                "Формат напоминалки:\n" +
                "/noti [минуты] [сообщение]\n\n" +
                "Примеры:\n" +
                "/noti 5 Проверить почту\n" +
                "/noti 30 Сделать перерыв\n" +
                "/noti 60 Позвонить маме",
                GetSecondaryMenuKeyboard());
            return;
        }

        if (!int.TryParse(parts[1], out int minutes) || minutes <= 0)
        {
            await SendMessageWithMenu(chatId,
                "Укажите корректное количество минут (больше 0)",
                GetSecondaryMenuKeyboard());
            return;
        }

        string message = parts[2];

        await CreateNotification(chatId, minutes, message);
    }

    static async Task HandleQuickNotification(long chatId, int minutes, string message)
    {
        await CreateNotification(chatId, minutes, message);
    }

    static async Task CreateNotification(long chatId, int minutes, string message)
    {
        await SendMessageWithMenu(chatId,
            $"Напоминалка установлена на {minutes} минут!\nСообщение: \"{message}\"",
            GetSecondaryMenuKeyboard());

        // Создаем таймер
        var timer = new Timer(minutes * 60 * 1000);
        timer.Elapsed += async (sender, e) =>
        {
            await SendMessageWithMenu(chatId,
                $"Напоминание: {message}",
                GetMainMenuKeyboard());
            timer.Stop();
            timer.Dispose();

            if (userTimers.ContainsKey(chatId))
            {
                userTimers[chatId].Remove(timer);
                if (userTimers[chatId].Count == 0)
                    userTimers.Remove(chatId);
            }
        };

        timer.AutoReset = false;
        timer.Start();

        if (!userTimers.ContainsKey(chatId))
            userTimers[chatId] = new List<Timer>();

        userTimers[chatId].Add(timer);

        Console.WriteLine($"Напоминалка для {chatId} на {minutes} минут: {message}");
    }

    static ReplyKeyboardMarkup GetMainMenuKeyboard()
    {
        return new ReplyKeyboardMarkup
        {
            keyboard = new List<List<KeyboardButton>>
            {
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Факт" },
                    new KeyboardButton { text = "Шутка" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Совет" },
                    new KeyboardButton { text = "Конвертер" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Напоминалка" }
                }
            }
        };
    }

    static ReplyKeyboardMarkup GetSecondaryMenuKeyboard()
    {
        return new ReplyKeyboardMarkup
        {
            keyboard = new List<List<KeyboardButton>>
            {
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Факт" },
                    new KeyboardButton { text = "Шутка" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Совет" },
                    new KeyboardButton { text = "Конвертер" }
                },
                new List<KeyboardButton>
                {
                    new KeyboardButton { text = "Напоминалка" },
                    new KeyboardButton { text = "Главное меню" }
                }
            }
        };
    }

    static async Task SendMessageWithMenu(long chatId, string text, ReplyKeyboardMarkup keyboard)
    {
        try
        {
            var message = new Message
            {
                chat_id = chatId,
                text = text,
                reply_markup = keyboard
            };

            await TelegramApiService.Post(message, apiUrl + "sendMessage");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка отправки: {ex.Message}");
        }
    }
}

public static class TelegramApiService
{
    public static async Task<string> Get(string url)
    {
        HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);
        return await response.Content.ReadAsStringAsync();
    }

    public static async Task<string> Post<T>(T obj, string url)
    {
        try
        {
            HttpClient httpClient = new HttpClient();
            StringContent jsonContent = new StringContent(
                JsonConvert.SerializeObject(obj),
                Encoding.UTF8,
                "application/json"
            );
            HttpResponseMessage response = await httpClient.PostAsync(url, jsonContent);
            return await response.Content.ReadAsStringAsync();
        }
        catch
        {
            return "false";
        }
    }
}