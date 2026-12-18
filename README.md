# TrayLoom для Windows 11 x64

[![Latest release](https://img.shields.io/github/v/release/Beonyst/TrayLoom)](https://github.com/Beonyst/TrayLoom/releases/latest)
[![Windows x64](https://github.com/Beonyst/TrayLoom/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/Beonyst/TrayLoom/actions/workflows/windows.yml)
[![Windows 11](https://img.shields.io/badge/Windows_11-x64-0078D4)](https://github.com/Beonyst/TrayLoom/releases/latest)

<a id="russian"></a>

**Русский** · [English](#english)

## Описание

TrayLoom собирает доступные значки трея и ярлыки приложений в отдельной панели. Наведите указатель на значок TrayLoom или нажмите **Ctrl+Alt+T**, введите часть названия и нажмите **Enter**.

В профиле «Работа» можно собрать инструменты для связи, а в «Играх» скрыть всю группу. Правила по имени, EXE, пути, заголовку или подсказке распределяют элементы по группам. Расписание поддерживает дни недели и интервалы через полночь.

**Группы, скрытие и расстояние между значками действуют только в панели TrayLoom.** Windows управляет системной областью уведомлений. TrayLoom не изменяет Проводник.

## Установка через мастер

[Скачать TrayLoom-Setup-x64.exe](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-Setup-x64.exe) · [Релиз и SHA-256](https://github.com/Beonyst/TrayLoom/releases/latest)

Нужна Windows 11 x64. Установка выполняется для текущего пользователя без прав администратора. Среда выполнения .NET 8 включена. Интернет во время установки не требуется.

1. Сравните результат команды ниже с SHA-256 в релизе. Установщик без цифровой подписи, поэтому Windows может показать предупреждение о неизвестном издателе.
2. Если TrayLoom уже запущен, нажмите **Выход** в панели. Запустите мастер и прочитайте [политику конфиденциальности](installer/Privacy.ru.txt).
3. Оставьте предложенную папку `%LOCALAPPDATA%\Programs\TrayLoom` и нажмите **Установить**. Приложение появится в меню «Пуск».

```powershell
Get-FileHash .\TrayLoom-Setup-x64.exe -Algorithm SHA256
```

Удаление доступно через **Параметры → Приложения → Установленные приложения → TrayLoom**. Перед удалением завершите программу. Профили и настройки в `%APPDATA%\TrayLoom` сохраняются.

## Использование

1. В Windows откройте **Параметры → Персонализация → Панель задач → Другие значки области уведомлений** и включите TrayLoom.
2. В настройках TrayLoom включите **Наведение на значок TrayLoom**. Начальные задержки открытия и скрытия составляют 600 и 500 мс. Перемещайте курсор от значка к панели в удобном темпе. При возвращении в панель отсчёт скрытия отменяется.
3. Нажмите **+ Значок** для добавления локального EXE. Для доступа к скрытым кнопкам выберите **Показать скрытые значки** в самой панели, подождите секунду и откройте её снова через **Ctrl+Alt+T**.
4. Создайте группу, затем нажмите правой кнопкой на плитке, чтобы назначить группу или добавить элемент в избранное. Откройте **Правила и время** для автоматической сортировки и расписаний.

| Действие | Клавиши |
| --- | --- |
| Открыть панель | Ctrl+Alt+T, настраивается для профиля |
| Перейти к результатам | ↓ |
| Выполнить выбранное действие | Enter |
| Скрыть панель | Esc |

Чтение трея через UI Automation экспериментальное. Набор кнопок зависит от сборки Windows. В закрытом меню список может устареть. Перед вызовом программа повторно ищет уникальную кнопку. Для таких элементов используется символ ◈, а путь к EXE владельца обычно недоступен. Если кнопка отсутствует, добавьте локальный ярлык. Его запуск может открыть новый экземпляр программы.

## Запуск из архива

[Скачать TrayLoom-x64.zip](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-x64.zip). Распакуйте архив целиком и запустите `TrayLoom.exe`. Установленная и распакованная версии используют одни настройки. Перед переносом папки выключите автозапуск.

[Подробное руководство](docs/guide.ru.md) · [Проверки](CHECKS.md) · [Сборка](#build) · [Сообщить о проблеме](https://github.com/Beonyst/TrayLoom/issues)

---

<a id="english"></a>

[Русский](#russian) · **English**

## TrayLoom for Windows 11 x64

TrayLoom puts accessible tray buttons and application shortcuts in a searchable panel. Open it with **Ctrl+Alt+T**, type part of a name and press **Enter**. Organize apps into groups, mark favorites and schedule visibility by weekday. Work, Games and custom profiles have separate rules, schedules and shortcuts.

Grouping, spacing and visibility affect the TrayLoom panel only. Windows controls the native notification area. TrayLoom does not modify Explorer.

## Install

[Download the x64 installer](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-Setup-x64.exe) · [Release notes and checksums](https://github.com/Beonyst/TrayLoom/releases/latest)

Windows 11 x64 is required. The installer includes .NET 8 and runs offline for the current user without elevation. The executable is unsigned, so Windows may display an unknown publisher warning.

```powershell
Get-FileHash .\TrayLoom-Setup-x64.exe -Algorithm SHA256
```

Compare the hash against the release. Quit any running copy, start the wizard, review the [privacy notice](installer/Privacy.en.txt) and install to the suggested folder. Launch TrayLoom from Start. To switch the interface to English, open **Настройки → Язык / Language → English** and choose **Сохранить**.

To uninstall, quit TrayLoom and open **Settings → Apps → Installed apps → TrayLoom**. Your preferences and logs remain in `%APPDATA%\TrayLoom`.

## Usage

1. Enable TrayLoom under **Settings → Personalization → Taskbar → Other system tray icons**.
2. Enable **Hover over TrayLoom** in the app. The initial open and hide delays are 600 and 500 ms. The panel stays open while you cross the gap from the icon. Returning to the panel cancels dismissal.
3. Add a local executable with **+ Icon**. To discover hidden icons, select **Show hidden icons** inside TrayLoom, wait a second, then reopen the panel with **Ctrl+Alt+T**.
4. Right-click a tile to assign a group or favorite. Use **Rules & time** to match items and schedule visibility. Press **↓** to navigate search results, **Enter** to activate and **Esc** to hide.

UI Automation support is experimental. Available buttons vary by Windows build. Cached items may become stale when the flyout closes. TrayLoom checks for a unique match before invoking a button. These entries use a generic ◈ symbol and may lack executable paths. A local shortcut can start another instance of the application.

## Run without installing

[Download TrayLoom-x64.zip](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-x64.zip), extract all files together and run `TrayLoom.exe`. Both packages share preferences. Disable start at sign-in before moving the folder.

<a id="build"></a>

## Сборка / Build

Windows 11 x64 · .NET 8 SDK · Inno Setup 6.3+ with Russian language files for packaging.

```powershell
dotnet build TrayLoom.sln -c Release
dotnet test Tests -c Release --no-build
.\installer\build.ps1 -Iscc "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
```

Use a clean `dist` directory. The script generates a self-contained app, installer, ZIP and `SHA256SUMS.txt`. [Report an issue](https://github.com/Beonyst/TrayLoom/issues) without attaching private settings or unreviewed logs.
