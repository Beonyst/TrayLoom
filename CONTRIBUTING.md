<a id="russian"></a>

**Русский** · [English](#english)

# Участие в TrayLoom

## Ошибки и предложения

Проверьте [открытые задачи](https://github.com/Beonyst/TrayLoom/issues). Если подходящей нет, [создайте задачу](https://github.com/Beonyst/TrayLoom/issues/new). Укажите версию TrayLoom, сборку Windows, способ установки, шаги воспроизведения, ожидаемый и фактический результат. Для ошибок наведения добавьте масштаб экрана, положение панели задач и уточните, закреплён ли значок.

Об уязвимостях сообщайте [приватно](SECURITY.md#russian). Соблюдайте [правила общения](CODE_OF_CONDUCT.md#russian).

## Подготовка изменений

1. Создайте ветку от `main` в своём форке. Посвятите каждый pull request одной задаче.
2. Следуйте [инструкции по сборке](README.md#build-ru). Добавьте тесты для изменённого поведения и выполните `dotnet test Tests -c Release`.
3. Вызовы Windows и UI Automation размещайте в `Windows/`. Если системная кнопка недоступна, сохраните возможность пользоваться локальными ярлыками.
4. Обновите русскую и английскую версии документации и интерфейса. Не добавляйте продукты сборки, ключи подписи, личные пути, настройки или журналы пользователя.

## Проверка и отправка

Для изменений панели проверьте переход от значка к окну, уход курсора, горячую клавишу и повторный запуск. Для изменений установщика проверьте установку и удаление в отдельной среде Windows 11. Используйте [список проверок](CHECKS.md). В описании pull request укажите версию Windows, выполненные проверки и то, что осталось непроверенным.

---

<a id="english"></a>

[Русский](#russian) · **English**

# Contributing to TrayLoom

## Bugs and feature requests

Check the [open issues](https://github.com/Beonyst/TrayLoom/issues). If none match, [open an issue](https://github.com/Beonyst/TrayLoom/issues/new). Include your TrayLoom version, Windows build, installation method, reproduction steps and expected and actual results. For hover issues, include display scaling, taskbar position and whether the icon is pinned.

Report vulnerabilities [privately](SECURITY.md#english). Follow the [code of conduct](CODE_OF_CONDUCT.md#english).

## Preparing a change

1. Create a branch from `main` in your fork. Keep each pull request focused on one task.
2. Follow the [build instructions](README.md#build). Add tests for the changed behavior and run `dotnet test Tests -c Release`.
3. Keep Windows and UI Automation calls in `Windows/`. Preserve local shortcut functionality when a system button is unavailable.
4. Update both the Russian and English documentation and interface. Keep build artifacts, signing keys, personal paths, user settings and logs out of the repository.

## Testing and submission

For panel changes, test moving from the icon to the window, moving away, using the hotkey and restarting the app. For installer changes, test installation and removal in a separate Windows 11 environment. Use the [test checklist](CHECKS.md). In the pull request description, list the Windows version, checks performed and anything left untested.
