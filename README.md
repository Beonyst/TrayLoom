<a id="russian"></a>

**Русский** · [English](#english)

# TrayLoom для Windows 11 x64

[![Последний релиз](https://img.shields.io/github/v/release/Beonyst/TrayLoom)](https://github.com/Beonyst/TrayLoom/releases/latest)
[![Windows x64](https://github.com/Beonyst/TrayLoom/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/Beonyst/TrayLoom/actions/workflows/windows.yml)
[![Лицензия MITNC-1.0](https://img.shields.io/badge/License-MITNC--1.0-red.svg)](LICENSE.md#russian)
[![Windows 11](https://img.shields.io/badge/Windows_11-x64-0078D4)](https://github.com/Beonyst/TrayLoom/releases/latest)

## Описание

TrayLoom собирает доступные кнопки трея и ярлыки приложений в отдельной панели. Нажмите **Ctrl+Alt+T**, введите часть названия и нажмите **Enter**. Панель также можно открыть щелчком по значку TrayLoom или наведением.

Например, в профиле «Работа» можно собрать приложения для связи в группу, а в «Играх» скрыть её. У каждого профиля свои назначения, правила, расписания и горячая клавиша. Избранное, группы и их порядок общие для всех профилей.

## Установка через мастер

[Скачать TrayLoom-Setup-x64.exe](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-Setup-x64.exe) · [Релиз и SHA-256](https://github.com/Beonyst/TrayLoom/releases/latest)

Требуется Windows 11 x64. Мастер устанавливает программу для текущего пользователя без прав администратора. Среда выполнения .NET 8 включена. Интернет во время установки не нужен.

```powershell
Get-FileHash .\TrayLoom-Setup-x64.exe -Algorithm SHA256
```

1. Сравните результат команды с SHA-256 в релизе. Установщик без цифровой подписи, поэтому Windows может показать предупреждение о неизвестном издателе.
2. Если TrayLoom уже запущен, нажмите **Выход** в панели. Запустите мастер и прочитайте [политику конфиденциальности](installer/Privacy.ru.txt).
3. Оставьте предложенную папку `%LOCALAPPDATA%\Programs\TrayLoom` и нажмите **Установить**. Программа появится в меню «Пуск».
4. Чтобы переключить интерфейс на английский, выберите **Настройки → Язык / Language → English → Сохранить**. Чтобы вернуться к русскому, выберите **Settings → Язык / Language → Русский → Save**.

При первой установке флажок **Запускать TrayLoom в трее при входе в Windows** включён. После перезагрузки войдите в свою учётную запись. TrayLoom загрузит последний профиль и появится в трее без открытия панели. Изменить выбор можно в **Настройки → Запуск при входе**. Автозапуск относится только к TrayLoom.

Для удаления завершите программу и откройте **Параметры → Приложения → Установленные приложения → TrayLoom**. Мастер удалит запись автозапуска этой копии. Профили, настройки и журналы в `%APPDATA%\TrayLoom` сохраняются.

## Использование

1. Откройте **Параметры → Персонализация → Панель задач → Другие значки области уведомлений** в Windows и включите TrayLoom.
2. В настройках программы включите **Наведение на значок TrayLoom**. Задержки открытия и скрытия по умолчанию составляют 600 и 500 мс. Обе настраиваются от 100 до 5000 мс. Панель остаётся открытой при переходе от значка к окну. Возврат курсора отменяет скрытие.
3. Нажмите **+ Значок**, чтобы добавить локальный EXE. Для доступа к скрытым кнопкам выберите **Показать скрытые значки** в панели TrayLoom, подождите секунду и откройте панель снова через **Ctrl+Alt+T**.
4. Создайте группу и нажмите правой кнопкой на плитке, чтобы назначить группу или добавить элемент в избранное. Скрытые элементы доступны в **Каталоге**.
5. Откройте **Правила и время**. Правила ищут совпадения по имени, EXE, пути, заголовку или подсказке. Ручное назначение имеет приоритет. Задайте дни недели и время скрытия значка, группы или всего профиля. Интервал с 22:00 понедельника до 08:00 заканчивается во вторник.

| Действие | Клавиши |
| --- | --- |
| Открыть панель | Ctrl+Alt+T, настраивается для профиля |
| Перейти к результатам | ↓ |
| Выполнить выбранное действие | Enter |
| Скрыть панель | Esc |

## Запуск из архива

[Скачайте TrayLoom-x64.zip](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-x64.zip), распакуйте архив целиком и запустите `TrayLoom.exe`. Установленная и распакованная версии используют одни настройки. Перед переносом папки выключите автозапуск.

## Ограничения

**Группы, скрытие и отступы действуют только в панели TrayLoom.** Windows управляет системной областью уведомлений. TrayLoom не изменяет Проводник.

Чтение трея через UI Automation экспериментальное. Набор кнопок зависит от сборки Windows. В закрытом меню список может устареть. Перед вызовом программа повторно ищет уникальную кнопку. Для таких элементов используется символ ◈, а путь к EXE владельца обычно недоступен. Если кнопка отсутствует, добавьте локальный ярлык. Его запуск может открыть новый экземпляр программы.

## Структура проекта

- `Core/` — модели, поиск, профили, расписания и хранение настроек.
- `Windows/` — Shell, UI Automation, горячие клавиши и координаты экрана.
- `App/` — интерфейс WPF, редакторы и диагностика.
- `Tests/` — модульные тесты. `installer/` — мастер и скрипт сборки.

<a id="build-ru"></a>

## Сборка

Нужны Windows 11 x64 и .NET 8 SDK. Для упаковки установите Inno Setup 6.3 или новее с файлами русского языка. Начните с пустой папки `dist`.

```powershell
dotnet build TrayLoom.sln -c Release
dotnet test Tests -c Release --no-build
.\installer\build.ps1 -Iscc "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
```

Скрипт создаёт автономную сборку, установщик, ZIP и `SHA256SUMS.txt`. См. [подробное руководство](docs/guide.ru.md) и [проверки](CHECKS.md) на русском языке. [Сообщить о проблеме](https://github.com/Beonyst/TrayLoom/issues). Не прикладывайте личные настройки и непроверенные журналы.

## Лицензия и участие

TrayLoom распространяется по [лицензии MITNC-1.0](LICENSE.md#russian) без гарантий. На компоненты .NET распространяются их собственные лицензии.

[Участие в проекте](CONTRIBUTING.md#russian) · [Правила общения](CODE_OF_CONDUCT.md#russian) · [Сообщить об уязвимости](SECURITY.md#russian)

---

<a id="english"></a>

[Русский](#russian) · **English**

# TrayLoom for Windows 11 x64

[![Latest release](https://img.shields.io/github/v/release/Beonyst/TrayLoom)](https://github.com/Beonyst/TrayLoom/releases/latest)
[![Windows x64](https://github.com/Beonyst/TrayLoom/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/Beonyst/TrayLoom/actions/workflows/windows.yml)
[![License MITNC-1.0](https://img.shields.io/badge/License-MITNC--1.0-red.svg)](LICENSE.md#english)
[![Windows 11](https://img.shields.io/badge/Windows_11-x64-0078D4)](https://github.com/Beonyst/TrayLoom/releases/latest)

## Description

TrayLoom brings accessible tray buttons and application shortcuts together in a separate panel. Press **Ctrl+Alt+T**, type part of a name and press **Enter**. You can also click the TrayLoom icon or hover over it to open the panel.

For example, you can group communication apps in the Work profile and hide the group in Games. Each profile has its own assignments, rules, schedules and hotkey. Favorites, groups and their order are shared across profiles.

## Install with the wizard

[Download TrayLoom-Setup-x64.exe](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-Setup-x64.exe) · [Release notes and SHA-256](https://github.com/Beonyst/TrayLoom/releases/latest)

Windows 11 x64 is required. The wizard installs the app for the current user without administrator rights. The .NET 8 runtime is included. Installation works offline.

```powershell
Get-FileHash .\TrayLoom-Setup-x64.exe -Algorithm SHA256
```

1. Compare the command output with the SHA-256 in the release. The installer is unsigned, so Windows may display an unknown publisher warning.
2. If TrayLoom is running, choose **Quit** in the panel. Start the wizard and read the [privacy notice](installer/Privacy.en.txt).
3. Keep the suggested folder `%LOCALAPPDATA%\Programs\TrayLoom` and select **Install**. The app will appear in the Start menu.
4. To switch the interface to English, select **Настройки → Язык / Language → English → Сохранить**. To switch back to Russian, choose **Settings → Язык / Language → Русский → Save**.

On first install, **Start TrayLoom in the notification area when I sign in to Windows** is selected by default. After restarting, sign in to your account. TrayLoom will load your last profile and appear in the tray without opening the panel. Change this in **Settings → Start at sign-in**. Only TrayLoom starts automatically.

To uninstall, quit the app and open **Settings → Apps → Installed apps → TrayLoom**. The uninstaller removes this copy’s startup entry. Profiles, settings and logs remain in `%APPDATA%\TrayLoom`.

## Usage

1. Open **Settings → Personalization → Taskbar → Other system tray icons** in Windows and enable TrayLoom.
2. In the app settings, enable **Hover over TrayLoom**. The default opening and hiding delays are 600 and 500 ms. Each is adjustable from 100 to 5000 ms. The panel stays open while you move from the icon to the window. Returning the pointer cancels dismissal.
3. Select **+ Icon** to add a local EXE. To access hidden buttons, select **Show hidden icons** inside TrayLoom, wait a second and reopen the panel with **Ctrl+Alt+T**.
4. Create a group and right-click a tile to assign a group or mark it as a favorite. Hidden items are available in **Catalog**.
5. Open **Rules & time**. Rules match a name, EXE, path, title or tooltip. Manual assignments take priority. Set the days and times to hide an icon, a group or the entire profile. An interval from 22:00 on Monday to 08:00 ends on Tuesday.

| Action | Keys |
| --- | --- |
| Open the panel | Ctrl+Alt+T, customizable per profile |
| Move to results | ↓ |
| Activate the selected item | Enter |
| Hide the panel | Esc |

## Run without installing

[Download TrayLoom-x64.zip](https://github.com/Beonyst/TrayLoom/releases/latest/download/TrayLoom-x64.zip), extract all files together and run `TrayLoom.exe`. The installed and extracted versions share settings. Disable start at sign-in before moving the folder.

## Limitations

**Grouping, hiding and spacing apply only to the TrayLoom panel.** Windows controls the native notification area. TrayLoom does not modify Explorer.

Tray discovery through UI Automation is experimental. Available buttons vary by Windows build. The list may become stale while the flyout is closed. TrayLoom checks for a unique match before invoking a button. These entries use the ◈ symbol and usually lack the owner’s executable path. If a button is missing, add a local shortcut. Launching it may open a new instance of the app.

## Project structure

- `Core/` contains models, search, profiles, scheduling and settings storage.
- `Windows/` handles Shell, UI Automation, hotkeys and screen coordinates.
- `App/` contains the WPF interface, editors and diagnostics.
- `Tests/` contains unit tests. `installer/` contains the wizard and packaging script.

<a id="build"></a>

## Build

Use Windows 11 x64 and the .NET 8 SDK. For packaging, install Inno Setup 6.3 or later with Russian language files. Start with an empty `dist` directory.

```powershell
dotnet build TrayLoom.sln -c Release
dotnet test Tests -c Release --no-build
.\installer\build.ps1 -Iscc "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
```

The script creates a self-contained build, installer, ZIP and `SHA256SUMS.txt`. See the [detailed guide](docs/guide.ru.md) and [test checklist](CHECKS.md) in Russian. [Report an issue](https://github.com/Beonyst/TrayLoom/issues). Do not attach private settings or unreviewed logs.

## License and community

TrayLoom is distributed under the [MITNC-1.0 License](LICENSE.md#english) without warranty. The .NET components are covered by their own licenses.

[Contributing](CONTRIBUTING.md#english) · [Code of conduct](CODE_OF_CONDUCT.md#english) · [Report a vulnerability](SECURITY.md#english)
