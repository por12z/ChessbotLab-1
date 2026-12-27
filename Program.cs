using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ChessBot
{
    public class Program
    {
        private static readonly string Token = "9090844827:AAFGrKT6Z1Czo4xlxPHYC8--07JV2RpcYQM";

        private static OpeningCatalog _catalog = new OpeningCatalog();

        public static async Task Main()
        {
            var bot = new TelegramBotClient(Token);
            var me = await bot.GetMe();
            Console.WriteLine($"Бот @{me.Username} запущен. Нажмите Enter для выхода.");

            using var cts = new CancellationTokenSource();

            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>()
            };

            bot.StartReceiving(
                updateHandler: HandleUpdateAsync,
                errorHandler: HandleErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: cts.Token
            );

            Console.ReadLine();
            cts.Cancel();
        }

        private static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
        {
            if (update.Type == UpdateType.Message && update.Message?.Text != null)
            {
                await HandleMessageAsync(bot, update.Message, ct);
            }
            else if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery != null)
            {
                await HandleCallbackAsync(bot, update.CallbackQuery, ct);
            }
        }

        private static async Task HandleMessageAsync(ITelegramBotClient bot, Message msg, CancellationToken ct)
        {
            string text = msg.Text;
            long chatId = msg.Chat.Id;

            if (text == "/start")
            {
                await bot.SendMessage(chatId,
                    "♟ <b>Каталог шахматных дебютов</b>\n\n" +
                    "• «Все дебюты» — полный список\n" +
                    "• «По категориям» — выбор категории\n" +
                    "• Или напишите название/ход для поиска.",
                    parseMode: ParseMode.Html,
                    replyMarkup: GetMainMenu(), cancellationToken: ct);
                return;
            }

            if (text == "📚 Все дебюты")
            {
                var all = _catalog.GetAll();
                await SendOpeningListAsync(bot, chatId, $"📚 Все дебюты ({all.Count})", all, ct);
                return;
            }

            if (text == "📂 По категориям")
            {
                var categories = _catalog.GetCategories();
                var rows = new List<InlineKeyboardButton[]>();
                foreach (var c in categories)
                    rows.Add(new[] { InlineKeyboardButton.WithCallbackData(c, $"cat:{c}") });

                await bot.SendMessage(chatId, "Выберите категорию:",
                    replyMarkup: new InlineKeyboardMarkup(rows), cancellationToken: ct);
                return;
            }

            var found = _catalog.Search(text);
            await SendOpeningListAsync(bot, chatId, $"🔍 «{text}» — найдено: {found.Count}", found, ct);
        }

        private static async Task HandleCallbackAsync(ITelegramBotClient bot, CallbackQuery cb, CancellationToken ct)
        {
            if (cb.Message == null) return;

            long chatId = cb.Message.Chat.Id;
            int messageId = cb.Message.MessageId;
            string data = cb.Data ?? "";

            await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);

            if (data.StartsWith("view:"))
            {
                int id = int.Parse(data.Substring(5));
                var opening = _catalog.GetById(id);
                if (opening == null) return;

                var backButton = new InlineKeyboardMarkup(new[]
                {
                    new[] { InlineKeyboardButton.WithCallbackData("⬅️ К списку", "back:all") }
                });

                await bot.EditMessageText(chatId, messageId, opening.ToHtml(),
                    parseMode: ParseMode.Html, replyMarkup: backButton, cancellationToken: ct);
            }
            else if (data.StartsWith("cat:"))
            {
                string category = data.Substring(4);
                var items = _catalog.ByCategory(category);
                await SendOpeningListAsync(bot, chatId, $"📂 «{category}» — {items.Count} шт.", items, ct, messageId);
            }
            else if (data == "back:all")
            {
                var all = _catalog.GetAll();
                await SendOpeningListAsync(bot, chatId, $"📚 Все дебюты ({all.Count})", all, ct, messageId);
            }
        }

        private static async Task HandleErrorAsync(ITelegramBotClient bot, Exception exception, HandleErrorSource source, CancellationToken ct)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
            await Task.CompletedTask;
        }

        private static ReplyKeyboardMarkup GetMainMenu()
        {
            return new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton[] { "📚 Все дебюты", "📂 По категориям" }
            })
            {
                ResizeKeyboard = true
            };
        }

        private static async Task SendOpeningListAsync(ITelegramBotClient bot, long chatId,
            string title, List<Opening> items, CancellationToken ct, int? editMessageId = null)
        {
            if (items.Count == 0)
            {
                await bot.SendMessage(chatId, "Ничего не найдено.", cancellationToken: ct);
                return;
            }

            var rows = new List<InlineKeyboardButton[]>();
            foreach (var o in items)
                rows.Add(new[] { InlineKeyboardButton.WithCallbackData(o.Name, $"view:{o.Id}") });

            var keyboard = new InlineKeyboardMarkup(rows);

            if (editMessageId != null)
            {
                await bot.EditMessageText(chatId, editMessageId.Value, title, replyMarkup: keyboard, cancellationToken: ct);
            }
            else
            {
                await bot.SendMessage(chatId, title, replyMarkup: keyboard, cancellationToken: ct);
            }
        }
    }
}