# LogHub

[![build](https://github.com/MikheevaDasha/LogHab_practice/actions/workflows/build.yml/badge.svg)](https://github.com/MikheevaDasha/LogHab_practice/actions/workflows/build.yml)

Система сбора и обработки логов (сквозной проект практикума «Паттерны программирования»).
Вариант 1: plain text `[дата] УРОВЕНЬ сообщение`, приёмники — консоль и файл, ротация файлов по размеру.

Работа 4 (Git, среда и SOLID): рефакторинг god-класса `LogProcessingModule` на слои.
Отчёт — [docs/ЛР1.md](docs/ЛР1.md).


## Запуск

```bash
dotnet build -c Release -warnaserror
dotnet test
dotnet run --project src/LogHub -- data/sample.log            # конфигурация: loghub.config
dotnet run --project src/LogHub -- data/sample.log my.config  # своя конфигурация
```

Требуется .NET SDK 8.0 или новее (проект собирается под `net8.0`; чтобы перейти на SDK 10,
поменяйте `TargetFramework` в `Directory.Build.props` и `dotnet-version` в `.github/workflows/build.yml`).

## Конфигурация (`loghub.config`)

| Ключ | Значения | По умолчанию |
|---|---|---|
| `sink` | `console`, `file`, `telegram` | `console` |
| `format` | `plain`, `json`, `message` | `plain` |
| `minSeverity` | `Debug`, `Info`, `Warning`, `Error`, `Critical` | `Debug` |
| `path` | путь к файлу (для `sink=file`) | `loghub.out.log` |
| `maxFileBytes` | лимит размера до ротации, байт | `1048576` |
| `maxBackups` | число копий `path.1 … path.N` | `3` |

Для `sink=telegram` задайте переменные окружения `TELEGRAM_BOT_TOKEN` и `TELEGRAM_CHAT_ID`.

Ожидаемый вывод на `data/sample.log` при `minSeverity=Debug` и `sink=console`: последняя строка `Записано: 52, пропущено: 8`.

## Структура

```
src/LogHub/
  Model/            LogRecord, Severity, ProcessingResult
  Parsing/          ILogParser, PlainTextLogParser            (разбор)
  Filtering/        ILogFilter, MinSeverityFilter             (фильтрация)
  Formatting/       ILogFormatter + Plain/Json/MessageOnly    (форматирование)
  Sinks/            ILogSink, ILogSinkFactory, Console/Rotating file/Telegram (запись)
  Infrastructure/   ILogFileStore, IConsoleOutput и их реальные реализации (диск, консоль)
  Processing/       LogProcessor, PluginCatalog
  Config/           LogHubConfig
  Program.cs        композиционный корень
tests/LogHub.Tests/ xUnit; диск, сеть и БД в тестах не используются
data/sample.log     60 строк, 8 из них некорректные
```

## Как добавить свой приёмник (OCP)

Создайте один новый файл в `src/LogHub/Sinks/` с классом, реализующим `ILogSink`, и фабрикой,
реализующей `ILogSinkFactory` (публичный конструктор без параметров). Больше ничего править не нужно:
`PluginCatalog` найдёт фабрику сам, а имя из `Name` можно сразу писать в `sink=`.
Образец — `TelegramSink.cs`.
