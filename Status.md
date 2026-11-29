# Статус разработки Studio

Обновлено 29.11.2026. Текущая поставка Studio **1.2611.29.1-alpha**. [План и ближайшая очередь](Plan.md#ближайшая-очередь) · [Модель проекта](ProjectModel.md).

После завершения этапа обновлять дату, отмечать доступные изменения, результаты проверок и оставшиеся ограничения. Приоритеты и критерии реализации вести в Plan.md.

<a id="studio-current-slice"></a>
## Текущий срез · 29.11.2026

- **Инструкции UI.** Добавлен скилл
  [truemoon-studio-ui](.agents/skills/truemoon-studio-ui/SKILL.md) для настольного
  редактора и адресных задач Python/Web. Проверены структура скилла и ссылки.

- **Композиция настольной Studio (UIA5).** Список проектов, просмотр, редактор
  и тайтлбар создаются по интерфейсным фабрикам; тема, заголовок и состояние
  черновика исходят из модели. Workspace сохраняет одно окно, прямой запуск —
  отдельное. Studio закрепляет TrueMoon **1.2611.29.1-alpha**: из общего
  манифеста импортированы 12 архивов с проверенными SHA-256.
- **Приёмка UIA5.** Release/net11.0: 56 проверок фабрик, окон, списка проектов
  и реального IPC; 9 проверок raster-хоста и просмотра; 31 проверка таймлайна
  с CPU raster/PNG и routed input; 1 сквозной HTTP-сценарий и 1 нативный
  OpenGL-тест в изолированных QA сессиях. Последний подтвердил present
  и штатное закрытие 11 окон с HTTP-хостом, включая resize/seek.
  Ошибок и пропусков в этих прогонах нет.
  Evidence: `src/.local/uia5.5-acceptance/`. Физический ввод и смена
  DPI между мониторами этим срезом не проверены.
- **Поставка.** Полный прогон Release для **1.2611.23.8-alpha** дал 980
  пройденных, 5 пропущенных и 0 ошибок. Проверены справка CLI в опубликованном
  EXE и MP4 из двух ревизий изолированного проекта. [Проверки](#studio-native-clip-audio).
- **Настольная Studio.** В **1.2611.21.11-alpha** список,
  просмотр и редактор используют один оконный хост. Профиль интерфейса и
  миграция из просмотра опубликованы в `origin/main` коммитом `f97d98d`
  (**1.2611.21.7-alpha**). [Проверки](#studio-single-window).
- **Проверки поставки 1.2611.21.11-alpha.** Полный Release-прогон .NET 11
  перед отправкой дал 869 пройденных, 5 пропущенных и 0 упавших тестов.
  TRX и raster сохранены в `src/.local/delivery-20261121-1.2611.21.11/`.
- **C# CLI.** Чтение schema2, перенос и обрезка клипа опубликованы в
  `origin/main` коммитом `8940116` (**1.2611.21.12-alpha**).
  [Команды и проверки](#studio-native-cli).
- **Медиа из CLI.** Выдача метаданных и кадра в PNG опубликована в
  `origin/main` коммитом `89b1224` (**1.2611.21.13-alpha**).
  [Проверки](#studio-native-media-cli).
- **CPU-экспорт из CLI.** Запуск, статус, отмена и скачивание MP4
  опубликованы в `origin/main` коммитом `e9a2365` (**1.2611.21.14-alpha**).
  [Проверки](#studio-native-export-cli).
- **Восстановление CPU-экспорта.** `backend-export-recover` опубликован
  в `origin/main` коммитом `2d83f03` (**1.2611.21.15-alpha**).
  [Проверки](#studio-native-export-recover).
- **CPU-воркер на C#.** Экспорт schema2, рабочий просмотр и аниматик
  опубликованы в `origin/main` коммитом `0f97824` (**1.2611.21.16-alpha**).
  [Проверки](#studio-csharp-export-worker).
- **Подготовка workflow на C#.** Studio **1.2611.21.17-alpha** готовит граф
  «Генерации по черновику» в общем backend. Пакеты обновлены до
  **TrueMoon 1.2611.21.9-alpha**. [Проверки](#studio-csharp-workflow-prepare).
- **Исполнение workflow на C#.** В **1.2611.21.19-alpha** тот же EXE управляет
  сервером ComfyUI, отправкой, остановкой, проверкой и восстановлением
  результата «Генерации по черновику». [Проверки](#studio-csharp-workflow-run).
- **CLI подготовки генерации.** В **1.2611.22.1-alpha** тот же EXE готовит
  workflow, читает квитанцию и проверяет входы через HTTPv1 общего backend.
  Опубликовано в `origin/main` коммитом `58f9b5d`. [Проверки](#studio-native-transfer-cli).
- **CLI управления генерацией.** В **1.2611.22.2-alpha** тот же EXE запускает,
  читает статус, останавливает и собирает результат через общий backend.
  Опубликовано в `origin/main` коммитом `1b0c3f6`. [Проверки](#studio-native-transfer-run).
- **Контекст проекта и блока из CLI.** В **1.2611.22.3-alpha**
  `backend-agent-context` читает schema2, возвращает сохранённую ревизию,
  SHA и связи выбранного действия или источника через общий backend.
  Опубликовано в `origin/main` коммитом `8ed79b4`. [Проверки](#studio-native-agent-context).
- **Чтение заданий агента из CLI.** В **1.2611.22.4-alpha** доступны список
  заданий и полная сохранённая запись по ID через общий backend.
  Опубликовано в `origin/main` коммитом `1f51854`. [Проверки](#studio-native-agent-requests).
- **Создание задания агента из CLI.** В **1.2611.22.5-alpha** общий backend
  сверяет ревизию и SHA проекта, сохраняет задание с неизменяемым контекстом
  и возвращает прежнюю запись при точном повторе ключа.
  Опубликовано в `origin/main` коммитом `9dc87e0`. [Проверки](#studio-native-agent-create).
- **Переходы задания агента из CLI.** В **1.2611.22.6-alpha** `claim`,
  `finish`, `fail` и `cancel` используют общий writer и сверяют
  ожидаемую ревизию задания. Опубликовано в `origin/main` коммитом
  `62625f7`. [Проверки](#studio-native-agent-update).
- **Разбивка сегмента из CLI.** В **1.2611.22.7-alpha** предпросмотр
  показывает бюджет текущего окна. Применение сохраняет действия и отметку
  о применении в одной ревизии проекта. [Проверки](#studio-native-agent-breakdown).
- **Правка действия из CLI.** Studio **1.2611.22.9-alpha** создаёт и
  правит сценарное действие через writer редактора и возвращает его ID
  для завершения задания агента. [Проверки](#studio-native-scenario-action).
- **Порядок действий и привязка из CLI.** Studio **1.2611.23.1-alpha**
  меняет порядок действий внутри сегмента и привязывает существующий
  источник через writer редактора. Опубликовано в `origin/main` коммитом
  `775526f`. [Проверки](#studio-native-scenario-order-source).
- **Карточка замысла из CLI.** Studio **1.2611.23.2-alpha** читает и частично
  обновляет `brief` через общий backend. Новые задания сохраняют актуальную
  карточку в снимке контекста. Опубликовано в `origin/main` коммитом
  `6ed60d9`. [Проверки](#studio-native-brief).
- **Сегменты из CLI.** Studio **1.2611.23.3-alpha** создаёт
  сегмент с монтажным окном и правит название и описание через общий backend.
  Опубликовано в `origin/main` коммитом `3a5abb0`.
  [Проверки](#studio-native-scenario-segment).
- **Регистрация видео из CLI.** Studio **1.2611.23.4-alpha**
  регистрирует готовый файл как дубль нового или существующего источника
  через общий backend. Квитанция возвращает ID источника, дубля и ассета.
  Опубликовано в `origin/main` коммитом `22b16c2`.
  [Проверки](#studio-native-video-registration).
- **Размещение клипа из CLI.** Studio **1.2611.23.5-alpha**
  размещает выбранный дубль в окне сегмента. Редактор может отменить
  размещение в текущей сессии. Опубликовано в `origin/main` коммитом
  `0271524`. [Проверки](#studio-native-clip-placement).
- **Сквозная приёмка CLI до MP4.** Изолированный проект собран из двух
  дублей через C# CLI. Проверены 72 кадра, стык, звук, SHA MP4 и повторное
  открытие. [Результаты](#studio-native-assembly).
- **Правка источника из CLI.** Studio **1.2611.23.6-alpha**
  изменяет название, заметки и промпт библиотечного источника через общий
  backend. Опубликовано в `origin/main` коммитом `cf65297`.
  [Проверки](#studio-native-source-patch).
- **Черновой источник из CLI.** Studio **1.2611.23.7-alpha**
  создаёт источник до появления первого дубля и позволяет привязать его к
  действию в цикле `prepare_block`. Опубликовано в `origin/main` коммитом
  `172071f`. [Проверки](#studio-native-source-create).
- **Звук клипов из CLI.** Studio **1.2611.23.8-alpha**
  включает и выключает звук дублей через общий backend. В двух MP4 проверены
  звук, кадры и SHA-256. [Проверки](#studio-native-clip-audio).
- **Папка проектов.** В **1.2611.21.18-alpha** обозреватель возвращает фокус
  выбранному проекту после перечитывания каталога. [Проверки](#studio-projects-folder-focus).
- **Формат проекта.** В **1.2611.21.20-alpha** обновление schema1 видно
  в списке и просмотре. Доступность команды сверяется при открытии.
  [Проверки](#studio-viewer-upgrade-discoverability).
- **Рабочий просмотр.** Одноразовые MP4 диапазона и аниматика хранятся в
  `%TEMP%\TrueMoon.Tales\Studio`. Постоянные каталоги текущего профиля
  перенесены в AppData. [Перенос и проверки](#studio-review-temp).
- **Генерация по черновику.** Так в библиотеке называется профиль Full
  Transfer. Готовый MP4 попадает в `video/`, а в списке отображается как
  «Дубль по черновику». Свободный дубль можно отправить в Корзину.
  [Хранение и проверки](#studio-full-transfer-storage).
- **Настройки.** Тема и размеры окон сохраняются в `ui.json` через TrueMoon.
  [Интерфейс](#studio-ui-preferences) · [Папка проектов](#studio-projects-folder-settings).
- **Файл проекта.** Новые проекты создаются как `Project.studio`. В
  **1.2611.21.21-alpha** автопоиск фильтрует папки по файлу проекта.
  Активный файл Клэр переименован в `Project.studio`. [Проверки](#studio-project-discovery).
- **Структура.** В рабочей копии **1.2611.20.13-alpha** Web, воркеры и скрипты
  разнесены по каталогам. [Сборка и приёмка](#studio-repository-layout).
- **Монтаж.** Результаты короткого пилота опубликованы в `5d69083`.
  На отдельной копии главы 14 собран эпизод на 4:39,9 с временной
  озвучкой. MP4 повторно создан после восстановления из ZIP и совпал по SHA-256.
  [Эпизод](#studio-ui11-chapter14-episode) · [Короткий пилот](#studio-ui11-pilot48).
- **Генерация и Windows.** Реальный Full Transfer ждёт согласованного
  GPU-прогона. Пакетная очередь зависит от его результатов. Физический
  ввод, DPI и вывод звука проверяются отдельно.
  [Full Transfer на фикстурах](#studio-full-transfer-run) ·
  [Ближайшая очередь](Plan.md#ближайшая-очередь).

<a id="studio-truemoon-20261122"></a>
## Обновление TrueMoon, 22.11.2026

Studio **1.2611.22.8-alpha** использует **TrueMoon 1.2611.22.7-alpha** из
коммита фреймворка `ce150a42c62c4a06bdc804052a61ff2ca924cf80`.
`Update-TrueMoonPackages.ps1` собрал 12 пакетов в локальные каталоги Studio.
Для каждого архива сверены ID, версия и SHA-256. `project.assets.json`
подтверждает восстановление всех двенадцати пакетов из этого комплекта.
[Подготовка пакетов](src/README.md#пакеты-truemoon).

Debug и Release собраны на SDK 11.0.100 с `runtime-async=on`. Опубликованный
локально Release EXE показал справку CLI и версию **1.2611.22.8-alpha**.
Сборка выдаёт прежние предупреждения `CS8669` в коде генератора Enerit.

Повторный полный Release-прогон дал **952 пройденных, 5 пропущенных и 0 ошибок**.
Четыре интеграционных теста требуют отдельных QA-фикстур или настоящего окна.
Тест символических ссылок пропущен из-за прав Windows. В первом прогоне обрыв
чанка MP4 дал `backend_unavailable` вместо `invalid_response`. Все восемь
сценариев скачивания прошли при целевом повторе, и сбой не воспроизвёлся в
полном повторном прогоне. GPU и ручной ввод в окне отдельно не проверялись.
Журналы, TRX и локальный publish сохранены в `src/.local/framework-update-20261122/`.

<a id="studio-native-transfer-cli"></a>
## Подготовка генерации из C# CLI, 22.11.2026

Studio **1.2611.22.1-alpha** добавляет `backend-transfer-prepare`,
`backend-transfer-job` и `backend-transfer-stage`. Маршруты проверяют токен
и передают наблюдаемую ревизию и SHA тому же backend по Enerit. Проверка
входов требует SHA запроса из квитанции. Старый снимок или неверный SHA
возвращает конфликт. При потере ответа CLI выводит ID для сверки квитанции.
[Команды](src/Verification/BackendHttp.md#native-transfer-cli) ·
[Контракт](API.md#native-transfer-http).

| Проверка | Сценарий |
|---|---|
| Квитанции из CLI и Enerit совпадают для 1 и 8 референсов, включая кириллицу и uint64. Нет запуска, правок проекта или новой истории | `FullTransfer_CSharpPrepareFreezesInputsAndSilentWorkflowWithoutPython` |
| Запрос без токена, дубликат поля, превышение размера формы, устаревшая ревизия и неверный SHA при проверке входов | `FullTransfer_CSharpPrepareFreezesInputsAndSilentWorkflowWithoutPython` |
| Ровно один POST при потере ответа и при получении чужого SHA в квитанции | `NativeTransferStage_SendsOnePostAndRequiresReconciliation` |

Целевой Release-прогон HTTP, CLI, совместной работы UI и CLI и Full Transfer
дал **68 пройденных, 0 пропущенных и 0 ошибок**. Проверки использовали
изолированные фикстуры и CPU-медиа. TRX и журнал находятся в
`src/.local/native-transfer-cli-20261122/`.

<a id="studio-native-transfer-run"></a>
## Управление генерацией из C# CLI, 22.11.2026

Studio **1.2611.22.2-alpha** добавляет `backend-transfer-launch`,
`backend-transfer-status`, `backend-transfer-stop` и `backend-transfer-collect`.
Запуск сверяет исходную ревизию и SHA проекта. Остановка активной попытки
проверяет ID и SHA запроса. Сбор сверяет текущий снимок проекта, SHA MP4
и происхождение дубля. При потере ответа CLI указывает команду проверки
статуса. [Команды](src/Verification/BackendHttp.md#native-transfer-run-cli) ·
[Контракт](API.md#native-transfer-run-http).

| Проверка | Сценарий |
|---|---|
| Запуск через CLI, статус в общем backend и остановка только по точному SHA. Повторный запуск отклонён | `FullTransfer_FromRaster_StagesRunsStopsRecoversAndRegistersAtMostOnce` |
| После аварии backend прерванный запуск остаётся `interrupted`. Готовый MP4 восстановлен при получении writer. SHA совпал, счётчик POST к ComfyUI сохранился. Повторный сбор вернул тот же снимок. Устаревшая ревизия и подмена MP4 отклонены | `FullTransfer_FromRaster_StagesRunsStopsRecoversAndRegistersAtMostOnce` |
| Потеря HTTP-ответа запуска. Одна попытка и отдельное чтение статуса без исходной ревизии | `NativeTransferLaunch_LostReplyUsesStatusWithoutReplay` |

Целевой Release-прогон HTTP, CLI, совместной работы UI и CLI и Full Transfer
дал **69 пройденных, 0 пропущенных и 0 ошибок**. Сервер ComfyUI был
имитатором, проверка MP4 использовала CPU-медиа. В первом прогоне тест
большого запроса подготовки получил сброс соединения при передаче тела.
После явной проверки `Content-Length` и проверки с `Expect: 100-continue`
сервер вернул 413 до передачи тела. TRX, журнал и raster находятся в
`src/.local/native-transfer-run-20261122/`.

<a id="studio-native-agent-context"></a>
## Контекст проекта и блока из C# CLI, 22.11.2026

Studio **1.2611.22.3-alpha**, Enerit protocol **31**. Команда
`backend-agent-context` читает сохранённую schema2 через HTTPv1
существующей сессии и тот же backend, что использует редактор.
Контекст включает замысел, сценарий, шкалу, дубли, связи продолжений,
доступность зарегистрированных медиа и ограниченные выдержки из документов
папки проекта. CLI сверяет SHA контекста и выбранный блок. Ревизия и SHA
точных байтов файла доступны для последующих команд записи.
[Контракт](API.md#native-agent-context) ·
[Команды](src/Verification/BackendHttp.md#studio-native-agent-context-cli).

| Проверка | Результат |
| --- | --- |
| `NativeContext_ReadsSavedProjectAndActionThroughHttpAndEnerit` | Реальный EXE, HTTP и дочерний Enerit backend. Подтверждены обзор, действие из нескольких клипов, соседи, продолжение, alias медиа, SHA и усечение Markdown. Файлы фикстуры и истории совпали побайтно |
| `NativeContext_ResolvesSourceLabelsAndActionTitles_RejectsAmbiguousAndUnknownSelectors` | Общий источник в двух действиях, действие без дублей, 404/409, HTTP 403 без токена и отсутствие изменений |
| `AgentContext_ReadsWithoutOwningWriter_AndRequiresExplicitMigration` | Чтение при отдельном владельце writer. Для schema1 требуется явная миграция |
| `NativeContext_RejectsWrongSelectorOrSnapshotSha` | CLI отклоняет ответ с другим селектором или SHA после одного запроса |

Release .NET 11 по CLI, HTTP, IPC, backend и потере ответа: **95 пройдено,
0 пропущено, 0 упало**. TRX в
`src/.local/native-agent-context-20261122/release.trx`. В сборке остаётся
предупреждение CS8669 в сгенерированном коде Enerit.
Проверки выполнены на синтетических проектах без GPU. Python/Web
продолжает обслуживать schema1 и команды для заданий агентам.

<a id="studio-native-agent-requests"></a>
## Чтение заданий агента из C# CLI, 22.11.2026

Studio **1.2611.22.4-alpha**, Enerit protocol **32**. Команды
`backend-agent-requests` и `backend-agent-request --id <id>` читают
существующие JSON из `Production/AgentRequests` открытого проекта schema2.
Список сохраняет порядок и поля Python/Web. Запрос по ID передаёт полную
запись, включая исходный контекст, предложение и собственную ревизию
задания. Для изменения состояния задания по-прежнему используется Python/Web.
[Контракт](API.md#native-agent-requests) ·
[Команды](src/Verification/BackendHttp.md#studio-native-agent-requests-cli).

| Проверка | Результат |
| --- | --- |
| `NativeAgentRequests_ListsLegacySummariesAndReadsExactSavedRequestWithoutWriting` | Реальный CLI, HTTP и дочерний Enerit backend. Совпали JSON полной записи, исходный SHA контекста и SHA файлов фикстуры. Подтверждены кириллица, UTF-8 BOM, scope, результат и предложение |
| `NativeAgentRequests_AppliesLimitAndTieBreakWithoutLosingDirectLookup` | Из 202 записей возвращаются 200 новейших. При равном времени порядок задаёт ID. Старое задание доступно по ID |
| `NativeAgentRequests_RejectsMissingInvalidAndForeignRecordsAndRequiresToken` | Пустая папка заданий не создаётся. Отсутствующее, чужое и неверно заданное задание дают отдельные ошибки. Проверены токен и метод GET |
| `NativeAgentRequests_RefusesOversizedDetailButKeepsSummaryAvailable` | Контекст с полем на 700 КиБ проходит через IPC. Превышение лимита даёт HTTP 413, краткая запись остаётся доступной |
| `NativeAgentRequests_RefusesOversizedListInsteadOfReturningPartialRows` | Список сверх лимита возвращает HTTP 413. Запись доступна по ID |
| `NativeAgentRequests_RejectsProtectedProductionDirectory` | Защищённая в профиле папка заданий недоступна обеим командам |
| `AgentRequests_ReadsWithSeparateWriterAndRequiresExplicitMigration` | Чтение при отдельном владельце writer. Для schema1 нужна явная миграция проекта |

Release .NET 11 по CLI, HTTP, IPC, backend и потере ответа: **102 пройдено,
0 пропущено, 0 упало**. TRX в
`src/.local/native-agent-requests-20261122/release.trx`. Проверки выполнены
на изолированных фикстурах без GPU. В сборке остаётся предупреждение CS8669
в сгенерированном коде Enerit.

<a id="studio-native-agent-create"></a>
## Создание задания агента из C# CLI, 22.11.2026

Studio **1.2611.22.5-alpha**, Enerit protocol **33**.
`backend-agent-request-create` сохраняет задание schema2 под существующим
writer через HTTPv1 и Enerit. Задание начинается в `pending` с ревизией 1.
Точная ревизия и SHA проекта проверяются перед публикацией файла по
стабильному ID из `client_key`. Полная запись сохраняет контекст v3 и SHA
снимка. Команда возвращает короткую квитанцию для последующего чтения по ID.
Ключи из Python/Web считаются занятыми.
[Контракт](API.md#native-agent-create) ·
[Команды](src/Verification/BackendHttp.md#studio-native-agent-create-cli).

| Проверка | Результат |
| --- | --- |
| `NativeCreate_FreezesContextAndLeavesProjectAndHistoryUnchanged` | Реальный EXE, HTTP и Enerit. Выбор блока и цель в UTF-8 с BOM. После правки Markdown в задании остался исходный текст. SHA снимка, проект и история сверены |
| `NativeCreate_ConcurrentDuplicateAndRestartUseOneSavedRequest` | Два одновременных запроса дали один файл. После правки проекта и перезапуска тот же ключ вернул прежнее задание, изменённые параметры дали 409 |
| `NativeCreate_RejectsRevisionAndShaConflictsBeforePublishing` | Старая ревизия и неверный SHA отклонены независимо. Ключ доступен для новой попытки после отказа |
| `NativeCreate_BindsScopeToSavedScenarioWithoutEditingIt` | Проверены `improve_block`, `prepare_block` и `breakdown_segment`, включая связи и SHA снимка |
| `NativeCreate_RejectsBadScopeAndLegacyKeyWithoutWriting` | Защита токеном. Чужое действие, неактуальная точка вставки и ключ прежнего Web-задания отклонены |
| `CreateAgentRequest_RequiresExistingWriter` | Прямой вызов без владения writer отклонён, папка заданий не создана |
| `NativeAgentCreate_LostHttpReplyIdentifiesSavedRequestWithoutAutomaticRetry` | HTTP-ответ прерван после сохранения. CLI отправил один POST, сообщил ID, а явный повтор вернул ту же квитанцию |

Release .NET 11 по CLI, HTTP, IPC, backend и потере ответа: **111 пройдено,
0 пропущено, 0 упало**. TRX в
`src/.local/native-agent-create-20261122/release.trx`. Проверки выполнены
на изолированных проектах без GPU. В сборке остаётся предупреждение CS8669
в сгенерированном коде Enerit.

<a id="studio-native-agent-update"></a>
## Переходы задания агента из C# CLI, 22.11.2026

Studio **1.2611.22.6-alpha**, Enerit protocol **34**. `claim`, `finish`,
`fail` и `cancel` работают через HTTPv1 и общий writer. Каждая команда
сверяет ревизию задания и публикует одно атомарное обновление. `finish`
и `fail` проверяют владельца, `cancel` сохраняет его при кооперативной
отмене. Исходный JSON контекста и его SHA сохранены даже для записей
Python/Web на мигрированной копии проекта.
[Контракт](API.md#native-agent-update) ·
[Команды](src/Verification/BackendHttp.md#studio-native-agent-update-cli).

| Проверка | Результат |
| --- | --- |
| `NativeAgentUpdate_ConcurrentClaimAndOwnerChecksGuardFinish` | У двух CLI один победитель. Чужой владелец, старая ревизия и терминальное состояние отклонены. Контекст, проект и история сохранены |
| `NativeAgentUpdate_FailStoresLongUnicodeResultAtCurrentProjectRevision` | 100 000 символов кириллицы прошли через Enerit. Ревизия при `fail` совпала с актуальной ревизией проекта |
| `NativeAgentUpdate_CancelAcceptsPendingOrRunningAndKeepsOriginalOwner` | Отмена `pending` и `running` с причиной и сохранением владельца. Проверен отказ без токена |
| `NativeAgentUpdate_FinishValidatesNewActionAgainstFrozenAndCurrentScenario` | `prepare_block` требует новой цели в том же сегменте. Действие из исходного снимка отклонено |
| `NativeAgentUpdate_FinishStoresScopedProposalWithoutApplyingIt` | Корректное предложение сохраняется в задании. Отсутствующее предложение и неверная длительность отклонены |
| `NativeAgentUpdate_UpdatesMigratedWebRequestWithoutReencodingItsSnapshot` | Задание Web на копии schema2 обновлено с сохранением исходного контекста и дополнительных полей |
| `AgentUpdate_RequiresExistingProjectWriter` | Прямой вызов без владения writer отклонён |
| `NativeAgentUpdate_LostHttpReplyRequiresReadingSavedRevisionWithoutAutomaticRetry` | После потери ответа состояние восстановлено чтением. Повтор со старой ревизией отклонён |

Release .NET 11 по CLI, HTTP, IPC, backend и потере ответа: **120 пройдено,
0 пропущено, 0 упало**. TRX в
`src/.local/native-agent-update-20261122/release.trx`. Проверки на
изолированных проектах выполнены без GPU. Предупреждение CS8669 в
сгенерированном коде Enerit сохраняется.

<a id="studio-native-agent-breakdown"></a>
## Предпросмотр и применение разбивки сегмента из C# CLI, 22.11.2026

Studio **1.2611.22.7-alpha**, Enerit protocol **35**. Backend рассчитывает
кадры разбивки по завершённому заданию. Применение требует ожидаемую
ревизию и SHA проекта. Общий writer добавляет текстовые действия для
аниматика и сохраняет отметку применения в одной транзакции. Отмена и
повтор в редакторе восстанавливают содержимое как единое действие, а
отметка продолжает защищать от повторного применения задания из CLI.
[Контракт](API.md#native-agent-breakdown) ·
[Команды](src/Verification/BackendHttp.md#studio-native-agent-breakdown-cli).

| Проверка | Результат |
| --- | --- |
| `NativeBreakdown_PreviewsAndAppendsTextActionsInOneUndoableCommit` | Предпросмотр побайтно сохранил проект и задание. Кадры совпали с расстановкой аниматика. Применение сохранило весь набор одной ревизией, проверены отмена и повтор |
| `NativeBreakdown_RejectsStaleBaselineAndDuplicateAfterRestart` | Отклонены старая ревизия и неверный SHA. Параллельные запросы дали одну запись. Повтор после перезапуска дал 409 |
| `NativeBreakdown_BlocksUnplaceableProposalWithoutWrites` | Перебор окна, неизвестная длительность существующего действия и занятый переход блокируют запись |
| `NativeBreakdown_StartsAtEmptyWindowOrAfterSavedDetachedClip` | Отсчёт идёт от начала пустого окна или от конца сохранённого клипа без связанного действия |
| `NativeBreakdown_HandlesExistingWebProposalAndHonorsLegacyAppliedMarker` | Предложение Python/Web читается после миграции. Прежняя отметка применения блокирует повтор |
| `NativeBreakdown_RefusesMissingOrUnfinishedRequests` | Отсутствующее и незавершённое задания отклонены без записи |
| `NativeBreakdown_LostHttpReplyLeavesOneApplicationAndCanBeReconciledByPreview` | После потери ответа предъявлен один POST, повторный предпросмотр подтвердил применение |

Release .NET 11 по CLI, HTTP, IPC, backend и ProjectStore дал **158
пройденных, 1 пропущенный, 0 упавших тестов**. Все 11 новых сценариев
прошли. Windows пропустила существующий тест символьных ссылок из-за
отсутствия привилегии их создания (1314). Проверки выполнялись на
изолированных копиях без GPU. TRX в
`src/.local/native-agent-breakdown-20261122/release.trx`.

<a id="studio-native-scenario-action"></a>
## Создание и правка действия из C# CLI, 22.11.2026

Studio **1.2611.22.9-alpha**, Enerit protocol **36**. Команда
`backend-scenario-action-save` создаёт действие в конце сегмента или
правит его по ID. HTTPv1 передаёт команду тому же backend и writer,
который обслуживает редактор. Новая запись сверяет ожидаемую ревизию и SHA.
Действие и квитанция ключа сохраняются одной транзакцией. Явный повтор
возвращает исходную квитанцию после других правок и перезапуска backend.
[Поля и ошибки](API.md#native-scenario-action) ·
[Команды](src/Verification/BackendHttp.md#studio-native-scenario-action-cli).

| Проверка | Сценарий |
| --- | --- |
| `NativeScenarioAction_CompletesClaimedRequestAndEditsSameAction` | `request → claim → создание → finish` через EXE. Общий backend видит то же действие. `finish` ссылается на сохранённый ID, сохраняет исходный контекст. Правка сохраняет ID, связи и клипы, повтор и совпадающая правка не добавляют историю |
| `NativeScenarioAction_RecoversLostReplyWithOneCommitAcrossConcurrentRetriesAndRestart` | Один POST при потерянном ответе, одна запись в истории. Параллельный повтор и повтор после перезапуска возвращают ту же квитанцию. Тот же ключ с другой формой или базой даёт 409 |
| `NativeScenarioAction_RejectsStaleRevisionWrongShaAndInvalidTargetWithoutWriting` | Старая ревизия, неверный SHA и неизвестный ID отклонены без записи. Дубликат поля отклонён CLI. Две первые параллельные отправки с валидной формой дали одно действие |

Целевой Release-прогон дал **53 пройденных, 0 пропущенных и 0 ошибок**.
Полный Release-прогон дал **955 пройденных, 5 пропущенных и 0 ошибок**.
Из пропущенных четыре требуют отдельных QA-фикстур или настоящего окна,
один требует права Windows на создание символических ссылок. Сквозные
сценарии использовали изолированный проект без GPU. Локальный Release publish
выдал EXE версии **1.2611.22.9-alpha** со справкой новой команды.
TRX, журналы и publish в `src/.local/native-scenario-action-20261122/`.

<a id="studio-native-scenario-order-source"></a>
## Порядок действий и привязка источника из C# CLI, 23.11.2026

Studio **1.2611.23.1-alpha**, Enerit protocol **37**. CLI переставляет
действия через проверку тайминга редактора и добавляет или обновляет связь
с существующим источником. Общий writer сверяет `expected_revision` и SHA,
сохраняет изменение и квитанцию одной транзакцией. Квитанции прежней команды
сохранения действия продолжают действовать. [HTTP-контракт](API.md#native-scenario-order-source) ·
[Команды](src/Verification/BackendHttp.md#studio-native-scenario-order-source-cli).

| Проверка | Результат |
| --- | --- |
| `NativeScenarioOrder_MovesWithinSegmentAndChecksTimingWithoutMovingClips` | Перестановка перед действием и в конец сохраняет клипы и окна. Чужой ID и недопустимый тайминг отклоняются без записи |
| `NativeScenarioSource_LinksExistingSourceAndUpdatesPurposeWithoutDuplicatingIt` | Добавление, смена и очистка назначения связи сохраняют прежние связи, библиотеку и монтаж. Совпадающая правка и неизвестный источник обходятся без записи |
| `NativeScenarioOperations_RejectConflictsAndReplayOneCommitAfterLostReplyAndRestart` | Для обеих операций старая ревизия, неверный SHA и смешанная форма отклоняются. Потеря ответа, параллельные повторы и перезапуск backend дают одну запись. Повтор ключа с другой операцией или базой даёт 409 |
| `NativeScenarioOperations_ReplaySaveReceiptWithPreviousSubmissionDigest` | Повтор `save` возвращает квитанцию, сохранённую с SHA запроса прежнего формата |

Целевой Release-прогон дал **22 пройденных, 0 пропущенных и 0 ошибок**.
Повторный полный Release-прогон дал **960 пройденных, 5 пропущенных и 0 ошибок**.
Четыре пропуска требуют отдельных QA-фикстур или настоящего окна, один — права
Windows на создание символических ссылок. Проверки новых команд использовали
изолированные проекты без GPU. В первом
полном прогоне тест `RangeReview_FromRaster_PreservesProjectCoordinatesAndMatchesFullExport`
получил `failed` от CPU-экспорта при сравнении с полным MP4. При отдельном
и полном повторе этот тест прошёл. Локальная публикация EXE подтвердила версию и
справку обеих команд. Отчёты и артефакты в `src/.local/native-scenario-order-source-20261123/`.

<a id="studio-native-brief"></a>
## Карточка замысла из C# CLI, 23.11.2026

Studio **1.2611.23.2-alpha**, Enerit protocol **38**. `backend-brief` читает
карточку с ревизией и SHA проекта. `backend-brief-update` передаёт общий
writer частичную правку, ожидаемую ревизию, SHA и ключ повтора. Правка и
квитанция сохраняются одной транзакцией. Конфликт и совпадающая правка
не меняют историю.

Миграция уже переносит исходную карточку в `project.properties.brief`.
Карточка остаётся в исходном `legacy_document`, а задания читают
сохранённую версию из `context.project.properties.brief`. Новые задания
получают свежий снимок, прежние сохраняют свои байты и SHA.
[Контракт](API.md#native-brief) · [Команды](src/Verification/BackendHttp.md#studio-native-brief-cli).

| Проверка | Сценарий |
| --- | --- |
| `NativeBrief_MigratesLegacyFieldsAndFreezesBriefForEachNewRequest` | Миграция синтетического schema1, чтение без записи, частичная правка, сохранность неизвестного поля и истории. Контекст до и после правки совпадает с соответствующей сохранённой ревизией, SHA сверены |
| `NativeBrief_RejectsStaleBaselineAndInvalidPatchAndSkipsNoOp` | Неверная ревизия и SHA отклоняются. Пустая форма, `null`, неизвестное поле и повтор ключа JSON отклоняются без записи. Совпадающее значение не меняет проект |
| `NativeBrief_RecoversLostPatchReceiptAfterConcurrentRetryAndRestart` | Потерянный ответ, переставленные поля, параллельные повторы и перезапуск возвращают исходную квитанцию. Повтор ключа с другой базой или правкой даёт 409 |

Целевой Release-прогон дал **47 пройденных, 0 пропущенных и 0 ошибок**.
Первый целевой прогон выявил искажение кириллицы в выводе Windows CLI.
После сериализации ответа в JSON с экранированием Unicode проверки прошли.
Повторный полный Release-прогон дал **963 пройденных, 5 пропущенных и 0 ошибок**.
Четыре пропуска требуют отдельных QA-фикстур или настоящего окна, один — права
Windows на создание символических ссылок. В первом полном прогоне Windows
отказала в доступе при ожидании завершения процесса в тесте отключения backend
при воспроизведении. Сбой не повторился при отдельной и полной проверках.
Миграция и новые записи проверены на синтетическом проекте без GPU. Локальная
публикация подтвердила версию EXE и наличие обеих команд в справке.
TRX и журналы в `src/.local/native-brief-20261123/` и
`src/.local/native-brief-validation-20261123/`.

<a id="studio-native-scenario-segment"></a>
## Создание и правка сегмента из C# CLI, 23.11.2026

Studio **1.2611.23.3-alpha**, Enerit protocol **39**. Команда
`backend-scenario-segment-save` использует правила редактора и общий writer.
Создание сохраняет сегмент, монтажное окно и квитанцию одной транзакцией.
Правка меняет название и описание с сохранением ID, действий и границ окна.
Запись сверяет ожидаемую ревизию и SHA. Точный повтор возвращает исходную
квитанцию после потери ответа и перезапуска backend.
[Контракт](API.md#native-scenario-segment) · [Команды](src/Verification/BackendHttp.md#studio-native-scenario-segment-cli).

| Проверка | Результат |
| --- | --- |
| `NativeScenarioSegment_CreatesWindowAndEditsTextWithoutChangingTimingOrActions` | Сегмент и окно между соседними окнами сохранены одним writer. Действие добавлено через CLI. После правки ID, окно, действия и клипы сохранены. Совпадающая правка не добавила историю |
| `NativeScenarioSegment_RejectsStaleBaselineAndInvalidWindowWithoutWrites` | Старая ревизия, неверный SHA, пересечение, пустое окно, выход за диапазон и ошибочная форма отклонены без записи. Параллельное создание сохранило один сегмент и одно окно |
| `NativeScenarioSegment_ReplaysLostCreateWithSameIdAfterEditAndRestart` | Один POST при потере ответа. Исходная квитанция после правки из редактора и перезапуска. Повтор ключа с изменённой формой или другой сценарной командой даёт 409 |

Целевой Release-прогон дал **25 пройденных, 0 пропущенных и 0 ошибок**.
Полный Release-прогон дал **966 пройденных, 5 пропущенных и 0 ошибок**.
Четыре пропуска требуют отдельных QA-фикстур или настоящего окна, один — права
Windows на создание символических ссылок. Сквозные проверки использовали
синтетические проекты без GPU. Локальная публикация подтвердила версию EXE и
справку команды. TRX и журналы в `src/.local/native-scenario-segment-20261123/`.

<a id="studio-native-video-registration"></a>
## Регистрация готового видео из C# CLI, 23.11.2026

Studio **1.2611.23.4-alpha**, Enerit protocol **40**. Команда
`backend-scenario-video-register` вызывает `import_video` через общий backend.
Writer сверяет ожидаемую ревизию и SHA-256 проекта и сохраняет регистрацию
и квитанцию одной записью. Backend разрешает ссылки с aliases, проверяет
видео через FFprobe и оставляет файлы по исходным путям. Точный повтор
возвращает сохранённые ID, а повтор ключа с изменённой формой даёт конфликт.
[Контракт](API.md#native-scenario-video) · [Команда](src/Verification/BackendHttp.md#studio-native-scenario-video-cli).

| Проверка | Результат |
| --- | --- |
| `NativeVideoRegistration_RegistersNewSourceAndAppendsTakeWithReadableFrames` | Два параллельных вызова создали одну запись. Добавление дубля сохранило ID источника. Метаданные и PNG прочитаны по ID зарегистрированных ассетов. Кадр совпал с декодированием исходника, SHA PNG проверен. Монтаж и байты видео сохранены |
| `NativeVideoRegistration_RejectsStaleProjectAndRefusedMediaWithoutWrites` | Старая ревизия, неверный SHA, отсутствующий или нечитаемый MP4, запрещённый путь и неизвестный источник отклонены без записи. Успешный вызов после отказов добавил ровно одну запись |
| `NativeVideoRegistration_ReplaysLostReceiptAfterRestartWithoutProbingAgain` | CLI отправил ровно один POST при потере ответа. После перезапуска повтор вернул прежние ID при отсутствии файла. Изменённый запрос с тем же ключом отклонён |

Целевой Release-прогон дал **19 пройденных, 0 пропущенных и 0 ошибок**.
Итоговый полный Release-прогон дал **969 пройденных, 5 пропущенных и 0 ошибок**.
Пять пропусков относятся к отдельным QA-фикстурам, настоящему окну и правам
Windows на символические ссылки. На первом полном прогоне один существующий
raster-тест столкнулся с блокировкой временного PNG при очистке. Этот тест
прошёл при целевом и полном повторе.
Проверки выполнены на синтетических видео и изолированном проекте без GPU.
Локальная публикация подтвердила версию EXE и справку новой команды.
Итоговые `focused-final.trx`, `release-final.trx` и журналы сохранены
в `src/.local/native-video-registration-20261123/`.

<a id="studio-native-clip-placement"></a>
## Размещение клипа из C# CLI, 23.11.2026

Studio **1.2611.23.5-alpha**, Enerit protocol **41**. Команда
`backend-scenario-clip-place` использует `place_clip` редактора. Общий writer
сверяет ожидаемую ревизию и SHA-256 проекта. Клип и квитанция сохраняются
одной записью. В редакторе эта правка входит в историю монтажа. Undo
удаляет размещение и сохраняет квитанцию, поэтому точный повтор команды
возвращает исходный ID без создания клипа.
[Контракт](API.md#native-scenario-clip) · [Команда](src/Verification/BackendHttp.md#studio-native-scenario-clip-cli).

| Проверка | Результат |
| --- | --- |
| `NativeClipPlacement_CommitsOnceAndAllowsRoutedEditorUndo` | Два параллельных вызова дали один клип, одну запись истории и одинаковые квитанции. Соседние клипы, окна и плановое время действия сохранены. Редактор открыл новый клип с кадром и отменил размещение через routed Undo. Повтор вернул квитанцию |
| `NativeClipPlacement_RejectsStaleBaselineAndInvalidPlacementWithoutWriting` | Старая ревизия, неверный SHA, чужой дубль, непривязанный источник, неверные границы, пересечение и выход за длину видео отклонены. Байты проекта и истории совпали. Исправленный запрос сохранился |
| `NativeClipPlacement_ReplaysLostReceiptAfterRestartAndRejectsChangedRequest` | При потере ответа CLI отправил один POST. Перезапущенный backend вернул прежний ID. Изменённые параметры с тем же ключом отклонены |

Целевой Release-прогон дал **22 пройденных, 0 пропущенных и 0 ошибок**,
полный Release-прогон — **972 пройденных, 5 пропущенных и 0 ошибок**.
Пять пропусков относятся к отдельным QA-фикстурам, настоящему окну и правам
Windows на символические ссылки. Проверки размещения прошли на синтетическом
видео с настоящим backend через Kestrel/Enerit и CPU raster. На первом целевом
прогоне загрузились две версии Skia из-за порядка запуска тестов. Тесты
декодирования теперь явно инициализируют Skia через TrueMoon.
Локальная публикация подтвердила версию EXE и справку новой команды.
TRX, журналы и raster manifest сохранены в `src/.local/native-clip-placement-20261123/`.

<a id="studio-native-assembly"></a>
## Сквозная сборка фрагмента из C# CLI, 23.11.2026

Приёмка на опубликованном коде Studio **1.2611.23.5-alpha** (`0271524`).
Для прогона подготовлен пустой изолированный `Project.studio` schema2,
24 кадра/с, 320 × 180, со включённым звуком дублей (`clip_audio`).
Два синтетических трёхсекундных MP4 были готовы до открытия проекта.
В headless-сессии `--serve-project` через C# CLI создан сегмент длиной 72
кадра, два действия и два источника с дублями. Источники привязаны к
действиям, затем размещены клипы. Все девять записей проверяли текущую
ревизию и SHA файла проекта. CPU-экспорт профиля `project` запущен,
дождался статуса `completed` и скачан командами того же EXE.
[Запуск и команды](src/Verification/BackendHttp.md#studio-native-cli) · [Экспорт](src/Verification/BackendExport.md#native-export-cli).

| Что проверили | Результат |
| --- | --- |
| Монтаж | Клип A занял кадры `[0, 36)`, исходный участок `[12, 48)`. Клип B занял `[36, 72)`, исходный участок `[6, 42)` |
| Длительность и декодирование | Контейнер, H.264 и AAC имеют старт 0 и длительность **3,000 с**. FFprobe насчитал **72** видеокадра при **24 кадрах/с**, FFmpeg 9.0.2 декодировал обе дорожки без ошибок |
| Кадры | По усреднённому RGB сверены все 72 кадра и исходные участки. Кадры 0–35 красные, 36–71 зелёные. PNG для кадров 0, 35, 36 и 71 сохранены |
| Звук | AAC stereo, **48 кГц**, **144 000** декодированных отсчётов на канал. В каждом 50-мс интервале обоих каналов измерен ожидаемый тон. На 1,500 с частота сменилась с **440 на 880 Гц**, минимальный перевес ожидаемого тона — **63,0 дБ** |
| MP4 и снимок экспорта | 77 379 байт. SHA-256 исходного файла рендера, статуса и скачанного MP4 совпал. SHA скачанного файла дополнительно проверен через `Get-FileHash`. `Request.json` соответствует ревизии 10, монтажу и SHA обоих исходников |
| Повторное открытие | В свежей сессии совпали ревизия **10**, SHA проекта, ID сегмента, действий, клипов, источников и дублей, а также статус экспорта. Сохранены девять побайтных снимков ревизий 1–9 |

SHA-256 MP4 — `8ed8dab1b786780cb63602d7806ca59c0c5fb559b9986f8c6a30879c6e3d1374`.
Проект, `fragment.mp4`, `acceptance.json`, исходные пробы, журнал команд
и снимок запроса сохранены в `src/.local/native-cli-assembly-20261123/run-af1c623c/`.
Приёмка использовала CPU, синтетические медиа и отдельный профиль. Обе
сессии завершены, их временное хранилище экспорта очищено.

При повторном прогоне с пустого проекта CLI выдал новые ID и новый SHA
монтажного снимка. Снова сверены все 72 кадра, смена звука на 1,500 с,
девять снимков истории и повторное открытие ревизии 10. SHA-256 второго
MP4 совпал с первым. Артефакты повторного прогона сохранены в
`src/.local/native-cli-assembly-20261123/run-539a52c7/`.

<a id="studio-native-source-patch"></a>
## Частичная правка источника из C# CLI, 23.11.2026

Studio **1.2611.23.6-alpha**, Enerit protocol **42**. Команда
`backend-scenario-source-patch` правит `title`, `notes` и `prompt` по
`source_id`. Writer сверяет ревизию и SHA-256 проекта и сохраняет
изменение с квитанцией за одну транзакцию. Точный повтор возвращает
сохранённую квитанцию. Правка действует на текущий библиотечный источник.
Задания сохраняют исходный снимок и SHA.
[Контракт](API.md#native-scenario-source-patch) · [Команда](src/Verification/BackendHttp.md#studio-native-source-patch-cli).

| Проверка | Результат |
| --- | --- |
| `NativeSourcePatch_CompletesAgentRequestWithoutChangingFrozenContextOrMontage` | Из CLI создано, взято и завершено задание. Длинный промпт сохранён с пробелами и переносами в одной ревизии. Текущий контекст содержит новый промпт, снимок задания сохранился побайтно. Дубли, другие свойства и монтаж совпали |
| `NativeSourcePatch_RejectsStaleAndInvalidEditsAndTreatsEqualValuesAsNoOp` | Старая ревизия, чужой SHA, неизвестный источник и некорректные формы отклонены без записи. Название изменено, заметки очищены. Прежний промпт сохранён. Совпадающая правка не добавила историю |
| `NativeSourcePatch_ReplaysLostReceiptAcrossConcurrentCallsAndRestart` | После потери ответа CLI отправил один POST. Параллельные повторы и запрос после перезапуска вернули исходную квитанцию. Изменённая форма с тем же ключом дала конфликт |

Целевой Release-прогон дал **20 пройденных, 0 пропущенных и 0 ошибок**.
Полный Release-прогон дал **975 пройденных, 5 пропущенных и 0 ошибок**.
Пять пропусков требуют отдельных QA-фикстур, настоящего окна или разрешения
Windows на создание символических ссылок. Локальная публикация подтвердила
версию и справку команды. TRX и журналы в `src/.local/native-source-patch-20261123/`.

<a id="studio-native-source-create"></a>
## Создание чернового источника из C# CLI, 23.11.2026

Studio **1.2611.23.7-alpha**, Enerit protocol **43**. Команда
`backend-scenario-source-create` принимает название, создаёт источник с
пустым списком дублей и возвращает `source_id`. Общий writer сверяет
ревизию и SHA проекта и сохраняет источник и квитанцию одной записью.
Точный повтор возвращает исходный ID после перезапуска backend.
[Контракт](API.md#native-scenario-source-create) · [Команды](src/Verification/BackendHttp.md#studio-native-source-create-cli).

| Проверка | Результат |
| --- | --- |
| `NativeSourceCreate_PrepareBlockFinishesWithDraftLinkedToNewAction` | Из CLI пройдены request, claim, создание действия и источника, запись промпта, привязка и finish. Сохранены связь, фиксированное окно, исходный снимок задания и байты предыдущей ревизии. Список дублей пуст. Ассеты и монтаж совпали |
| `NativeSourceCreate_RejectsStaleAndInvalidDraftsWithoutChangingProjectBytes` | Старая ревизия, неверный SHA, пустое название, лишние и повторяющиеся поля отклонены. Сохранены байты проекта и история. Исправленная форма создала один источник с обрезанными крайними пробелами в названии |
| `NativeSourceCreate_RecoversStableIdAfterLostReplyAndRestart` | При потере ответа CLI отправил один POST. Параллельные повторы и запрос после перезапуска вернули одну квитанцию. Тот же ключ с другим названием дал конфликт |

Целевой Release-прогон дал **23 пройденных, 0 пропущенных и 0 ошибок**.
Сквозной цикл прошёл на изолированном проекте через HTTP и Enerit.
Три полных Release-прогона дали по **977 пройденных, 5 пропущенных и 1 ошибке**.
В первом сбой дал тест экспорта с музыкой и кириллическими титрами.
В двух следующих экспорт с субтитрами завершился с `export_failed`, в
журнале воркера указан `Access to the path is denied`. Оба теста прошли
по отдельности, тест субтитров также прошёл на исходной **1.2611.23.6-alpha**.
Локальная публикация подтвердила версию и справку команды. TRX и журналы
в `src/.local/native-source-create-20261123/`.

<a id="studio-native-clip-audio"></a>
## Звук клипов из C# CLI, 23.11.2026

Studio **1.2611.23.8-alpha**, Enerit protocol **44**. Команда
`backend-montage-clip-audio` сохраняет `set_clip_audio` через тот же writer,
который обслуживает редактор. Writer проверяет `expected_revision` и SHA-256
проекта. Изменение записывается с квитанцией для точного повтора и доступно
для отмены в редакторе. Повторная установка текущего значения оставляет
ревизию и историю прежними.
[Контракт](API.md#native-montage-clip-audio) ·
[Команда](src/Verification/BackendHttp.md#studio-native-clip-audio-cli).

Изолированный проект schema2 собран командами C# CLI из двух синтетических
дублей со звуком. В ревизии 10 поле `clip_audio` отсутствовало. CLI включил
звук в ревизии 11, выключил в ревизии 12 и запустил CPU-экспорт обеих ревизий
с профилем `project`. Сверены SHA-256 двух неизменяемых запросов, SHA-256
оригиналов и совпадение SHA-256 каждого MP4 в статусе, на backend и после
скачивания. После повторного открытия сохранены позиции клипов и ревизия 12.
Проверены 11 снимков истории.

| Экспорт | Проверка звука PCM | SHA-256 MP4 |
|---|---|---|
| Ревизия 11, звук включён | 440 Гц до стыка на 1,500 с, 880 Гц после, в обоих каналах | `8ed8dab1b786780cb63602d7806ca59c0c5fb559b9986f8c6a30879c6e3d1374` |
| Ревизия 12, звук выключен | Все 144 000 отсчётов на канал равны нулю | `9c755de91df4cb2fa837e2538c5a0d18b22fc7ba23b091c4d93758ffb088ceba` |

Оба MP4 содержат 72 кадра H.264 при 24 кадрах/с и AAC стерео 48 кГц,
длительность 3,000 с. Стык проходит между кадрами 35 и 36 при нумерации с
нуля. SHA-256 всех декодированных видеокадров совпал.

`NativeClipAudio_PersistsToggleAndSharesEditorUndo` проверяет запись,
точный повтор и отмену из редактора через Enerit.
`NativeClipAudio_RejectsStaleBaselineAndSkipsNoOpWrites` проверяет
конфликт ревизии и SHA и установку прежнего значения. Целевой прогон
Release прошёл 25 проверок. Полный Release прошёл 980 проверок, 5 пропущены.
Локальная публикация подтвердила версию и справку CLI. MP4 и `acceptance.json` сохранены в
`src/.local/native-clip-audio-20261123/run-07478334/`, TRX и журналы
сборки в родительском каталоге.

<a id="studio-native-cli"></a>
## Чтение проекта и правка клипа из C# CLI, 21.11.2026

Версия **1.2611.21.12-alpha** добавляет `backend-project`, `backend-move` и
`backend-trim`. Тот же EXE обращается к уже запущенной сессии
`--serve-project` по loopback HTTPv1, передаёт токен, ожидаемую ревизию и
SHA, проверяет ответ и выводит JSON. Команда отправляет один запрос. При
конфликте или потере ответа требуется перечитать проект. Протоколы хранения
и IPC совместимы с предыдущей поставкой.
[Запуск и коды выхода](src/Verification/BackendHttp.md#studio-native-cli).

| Проверка | Сценарий |
|---|---|
| Чтение, один writer, запись истории и операция без изменений | `NativeMove_UsesExistingWriter_AndConflictsAndNoopDoNotWrite` |
| Обрезка и сверка сохранённого участка с итоговым SHA | `NativeTrim_ReturnsCommittedExtent_AndRejectsAStaleRepeat` |
| Отказ перед подключением при неверном URL или без SHA | `NativeProject_RefusesNoncanonicalServerAddresses`, `NativeMove_RequiresBaselineBeforeContactingServer` |
| Один POST при redirect, оборванном или недостоверном ответе | `NativeWrite_SendsOnePostAndRequiresReconciliationWhenTheReplyIsUnknown` |

Целевой Debug-прогон дал 10 пройденных тестов. Итоговый полный Release-прогон
дал 879 пройденных, 5 пропущенных и 0 упавших тестов. В одном из прогонов
существующий тест освобождения writer после аварии застал занятую блокировку.
Он прошёл при отдельной проверке и в итоговом полном прогоне.
TRX и raster находятся в `src/.local/native-cli-20261121/`.

<a id="studio-native-media-cli"></a>
## Метаданные и кадр из C# CLI, 21.11.2026

Версия **1.2611.21.13-alpha** добавляет `backend-media` и `backend-frame`.
Команды используют HTTPv1 существующей сессии и сверяют ассет, ожидаемую
ревизию и SHA проекта. Перед сохранением кадра CLI проверяет индекс, размеры
и SHA пикселей BGRA. PNG публикуется в указанной папке без перезаписи. JSON
содержит путь и SHA файла. Портирование использует существующие HTTP/IPC
контракты и разрешение алиасов на backend.
[Команды и примеры](src/Verification/BackendHttp.md#studio-native-cli).

| Проверка | Сценарий |
|---|---|
| Один backend для UI и EXE, алиасы, отсутствие изменений проекта и истории | `UiAndCli_ResolveAliasesAndReadExactSourceFrames_ThroughOneBackendWithoutWriting` |
| Выбор второго ассета и попиксельное совпадение PNG с независимым декодированием | `DistinctAssetIds_SelectTheirOwnFile_AndCliPngMatchesIndependentSecondAssetDecode` |
| Отказ при устаревшей ревизии, SHA или недоступном кадре | `NativeMediaAndFrame_RejectStaleBaselineAndUnavailableFrameWithoutWriting` |
| Неверный ассет или индекс, повреждённые пиксели и конкурентная запись PNG | `NativeMedia_ValidatesIdentityAndPixelsBeforePublishing` |
| Сохранение BGRA, включая полупрозрачные и полностью прозрачные пиксели | `NativeFrame_PngPreservesBgraIncludingNonopaquePixels` |

Целевой Debug-прогон дал 33 пройденных теста, включая CPU raster, IPC,
loopback HTTP и отдельный процесс EXE. Полный Release-прогон .NET 11 дал
886 пройденных, 5 пропущенных и 0 упавших тестов. В этом прогоне пропущены
отдельные проверки нативного окна, Windows-ссылок и интеграционных фикстур.
TRX и raster сохранены в `src/.local/native-media-cli-20261121/`.

<a id="studio-native-export-cli"></a>
## CPU-экспорт из C# CLI, 21.11.2026

Версия **1.2611.21.14-alpha** добавляет `backend-export-start`,
`backend-export-status`, `backend-export-cancel` и `backend-export-download`.
Запуск передаёт ключ и базовую ревизию и SHA проекта. Отмена использует
отдельную ревизию задания. При потере ответа CLI предлагает проверить статус
по ID задания. Скачивание сверяет статус `completed`, размер каждой части
до 256 КиБ и SHA-256 всего файла. После проверки CLI публикует MP4 под новым
именем и печатает квитанцию с путём, размером и SHA.

HTTPv1 и Enerit используют прежние контракты. В этой версии явное
восстановление задания доступно по HTTP и через Python CLI. Рендер выполняет
существующий Python CPU worker. [Команды и настройка](src/Verification/BackendExport.md#native-export-cli).

| Проверка | Сценарий |
|---|---|
| Старт с ревизией/SHA, один запрос рендера на ключ, статус, скачивание, H.264/AAC, 72 кадра и PCM | `Export_TrimmedMontageViaNativeCli_DownloadsVerifiedMp4_AndRecoversAfterRestart` |
| Конфликт ревизии задания, отмена, освобождение воркера, recovery без повторного рендера | `Export_ActiveWorkerIsReaped_AfterNativeCliCancelOrCrash_AndJobDoesNotReplay` |
| Последовательные смещения, SHA, оборванная часть и конкурентное создание файла | `NativeExportDownload_StreamsExactPartsAndPublishesOnlyVerifiedBytes` |
| Существующий файл назначения, потеря ответа запуска или отмены | `NativeExportDownload_RejectsExistingDestinationBeforeSendingARequest`, `NativeExportMutation_LostReplyIdentifiesJobWithoutReplay` |

Целевой Release-прогон дал 34 пройденных теста. Полный прогон
`dotnet test TrueMoon.Tales.Studio.slnx -c Release --no-restore` дал
897 пройденных, 5 пропущенных и 0 упавших. FFprobe и FFmpeg подтвердили
H.264/AAC, 72 кадра при 24 fps, ожидаемые участки изображения и звук на
синтетическом проекте. TRX, журналы и raster сохранены в
`src/.local/native-export-cli-20261121/`.

<a id="studio-native-export-recover"></a>
## Восстановление CPU-экспорта из C# CLI, 21.11.2026

В **1.2611.21.15-alpha** `backend-export-recover --url <url> --id <id>`
отправляет один POST в существующей writer-сессии. Backend сверяет снимок
задания и доказательство завершения, включая SHA MP4. При потере ответа CLI
предлагает запросить статус по тому же ID. При неизменных артефакте и статусе
повтор восстановления сохраняет ревизию задания.
[Команда и состояния](src/Verification/BackendExport.md#native-export-cli).

| Проверка | Сценарий |
|---|---|
| Аварийная остановка во время рендера, `interrupted`, повтор по тому же ID и ключу | `Export_ActiveWorkerIsReaped_AfterNativeCliCancelOrCrash_AndJobDoesNotReplay` |
| Сбой после записи результата, `completed`, скачивание исходного MP4 по SHA | `Export_NativeRecoverAfterCrashWithWorkerProof_PreservesOriginalMp4AndDoesNotReplay` |
| Повреждённый готовый MP4 получает `failed` | `Export_TrimmedMontageViaNativeCli_DownloadsVerifiedMp4_AndRecoversAfterRestart` |
| Потеря ответа без повтора POST, отказ от чужого или незавершённого статуса | `NativeExportMutation_LostReplyIdentifiesJobWithoutReplay`, `NativeExportRecover_RejectsUnrelatedOrNonterminalStatus` |

Счётчик в изолированной копии воркера подтвердил один запуск в каждом
из сценариев аварийной остановки. Байты проекта, история и запрос экспорта
сохранились.

Целевой Debug-прогон дал 47 пройденных тестов. Полный прогон
`dotnet test TrueMoon.Tales.Studio.slnx -c Release --no-restore` дал
901 пройденный, 5 пропущенных и 0 упавших тестов. TRX, журналы и raster
сохранены в `src/.local/native-export-recover-20261121/`.

<a id="studio-csharp-export-worker"></a>
## CPU-воркер на C#, 21.11.2026

В **1.2611.21.16-alpha** backend запускает отдельный процесс того же EXE.
C# читает замороженный запрос, выбирает кадры по исходным временным
меткам, накладывает переходы и титры через Skia и строит звуковой микс.
FFmpeg декодирует источники и пишет H.264/AAC. Перед сохранением квитанции
воркер повторно сверяет входы, проверяет потоки и SHA MP4.
При отмене backend закрывает канал воркера. На Windows Job Object также
завершает воркер и его FFmpeg-процессы при аварии владельца. Форматы запроса,
квитанции и recovery сохранены. Python по-прежнему используется в Web и
«Генерации по черновику». Раннер генерации теперь сам управляет блокировкой
и временем жизни своих процессов. Первый Release-прогон обнаружил его
зависимость от снятого с поставки `RunExport.py`; перенос этих функций
в раннер устранил отказ.
[Настройка](src/Verification/BackendExport.md#настройка).

| Проверка | Сценарий |
|---|---|
| Выбор 12 исходных кадров при дробной обрезке и скорости 1,25× | `Export_CSharpWorker_UsesTheExactSourceFramesForFractionalTrimAndRetime` |
| H.264/AAC, 72 кадра при 24 fps, паузы и RMS звука, скачивание по SHA | `Export_TrimmedMontageViaNativeCli_DownloadsVerifiedMp4_AndRecoversAfterRestart` |
| Кириллические титры, переход и PCM, субтитры, аниматик и диапазон | `Tracks_FromRaster_SaveCyrillicTitleAndMusic_AndReviewBeforeExport`, `Speech_FromRaster_KeepsVersionsAndRendersVerifiedSubtitle`, `Animatic_RasterPlaysFullTimelineWithVideoStillCardGapAndTemporarySound`, `RangeReview_FromRaster_PreservesProjectCoordinatesAndMatchesFullExport` |
| Отмена из CLI и окна, освобождение воркера после сбоя, восстановление без повторного рендера | `Export_ActiveWorkerIsReaped_AfterNativeCliCancelOrCrash_AndJobDoesNotReplay`, `Export_ActiveWorkspaceJobCancels_AndReopenDoesNotSubmit`, `Export_NativeRecoverWithLostTerminalStatus_PreservesOriginalMp4AndDoesNotReplay` |

Финальный `dotnet test TrueMoon.Tales.Studio.slnx -c Release --no-restore`
дал 902 пройденных, 5 пропущенных и 0 упавших тестов. Чистый publish
**1.2611.21.16-alpha** прошёл 5 проверок экспорта с FFmpeg и FFprobe 9.0.2
без настроенного Python. В поставке сохранён `FullTransferWorker`.
TRX, журналы и raster сохранены в `src/.local/csharp-export-worker-20261121/`.

<a id="studio-csharp-workflow-prepare"></a>
## Подготовка workflow на C#, 21.11.2026

Backend собирает API и UI графы Omni.v2 из поставляемых шаблонов, сверяет
метки времени черновика через FFprobe и сохраняет порядок Picture, Guide 0
и Video 1. Build содержит SHA входов, шаблонов и артефактов, размеры и время
изменения четырёх файлов моделей. Подготовка завершается публикацией
`Prepared.json` со `staged: false` и `enqueued: false`. Повтор того же запроса
читает прежнюю квитанцию. Для генерации сохранён отдельный Python-раннер.
[Настройка](Workspace.md#workspace-full-transfer).

Комплект **TrueMoon 1.2611.21.9-alpha** из поставки TrueMoon.Tales.Game
соответствует коммиту фреймворка `499f5fa`. Импортированы 12 архивов с
проверкой SHA-256 и nuspec. SDK .NET 11 и `runtime-async=on` сохранены.
Транзитивная версия SkiaSharp — **4.157.0**.

| Проверка | Сценарий |
|---|---|
| Подготовка с 1 и 8 референсами без настройки Python, отключение звукового потока, `uint64`, отсутствие очереди и записи проекта | `FullTransfer_CSharpPrepareFreezesInputsAndSilentWorkflowWithoutPython` |
| Структурное совпадение API/UI графов, конфигурации, списка входов и полей манифеста с Python | `FullTransfer_FromRaster_StagesRunsStopsRecoversAndRegistersAtMostOnce` |
| Выборочное продолжение по сохранённому снимку | `JobSnapshots_FromRaster_CompareArchivedContinuationsAndPrepareOnlySelectedFullTransfer` |

Сравнение учитывает новый UUID редакторского графа. Штатный Python-скрипт
`prepare.py` сохранён в поставке, чтобы раннер мог проверять его SHA в
прежних квитанциях. Первый целевой прогон выявил различие переводов строк
в `Preview/Prompt.txt`. После исправления байты совпали с Python.

Полный `dotnet test TrueMoon.Tales.Studio.slnx -c Release --no-restore`
дал 904 пройденных, 5 пропущенных и 0 упавших тестов. Чистый publish дал
2 пройденных сквозных сценария подготовки без настройки Python. Проверки
генерации использовали имитатор исполнителя. TRX, raster, restore log
и манифест импорта сохранены в `src/.local/native-workflow-20261121/`.

<a id="studio-csharp-workflow-run"></a>
## Исполнение workflow «Генерации по черновику» на C#, 21.11.2026

Studio **1.2611.21.19-alpha** запускает отдельную роль того же EXE после
записи `Run/Launch.json` с SHA снимков и воркера. Воркер через Python
вызывает CPU-валидацию и сервер ComfyUI. C# сверяет владельца временного
порта, фиксирует попытку перед POST, опрашивает историю с дедлайном и
следит за прогрессом. Отмена и авария backend завершают принадлежащие
заданию процессы. Потерянный ответ не запускает повторный POST.

Сборщик проверяет 24 кадра/с, число и размер кадров, отсутствие звукового
потока в MP4, размер последнего PNG и диагностику SageAttention/H3. Квитанция
завершения связывает SHA результата и сборки. Backend публикует MP4 в
`video/` и регистрирует дубль под единственным writer. При повторном
открытии он восстанавливает завершённую публикацию по квитанции. Для
прерванного запуска без результата остаётся запись о попытке.

Сквозной сценарий UiSession/Enerit использует настоящий backend и воркер,
а GPU-ответы возвращает изолированный имитатор ComfyUI. Фикстуры считают
POST для каждого задания и проверяют остановку, аварию backend и потерю
ответа после приёма запроса. Проверены восстановление между сбором и
публикацией, отказ при звуке и выходе из каталога, проверка SHA MP4 и
повторный сбор без новой записи в истории проекта. Старые Python-скрипты
сохранены для совместимости SHA подготовленных заданий и отдельного
ручного контура. Контактный лист и телеметрия NVIDIA относятся к ручному
диагностическому прогону. GPU-приёмка остаётся в UI-02.

Локально опубликованный EXE прошёл 4 целевых теста. При первом полном
прогоне два теста CPU-экспорта упали. Оба прошли при отдельном повторе,
затем полный Release-прогон дал 904 пройденных, 5 пропущенных и 0 ошибок.
TRX и снимки целевых проверок находятся в `src/.local/native-generation-20261121/`.

<a id="studio-full-transfer-storage"></a>
## Публикация и удаление дублей Full Transfer, 21.11.2026

С версии **1.2611.21.11-alpha** команда и способ получения дубля в интерфейсе
называются «Генерация по черновику». Для стандартного имени готового результата
библиотека показывает «Дубль по черновику». Сохранённые имена и идентификаторы
заданий обеспечивают совместимость с прежними проектами. Целевой Release-прогон
дал 9 пройденных тестов, включая raster/IPC проверку команды, генерации на
фикстуре и подписи результата. TRX и raster находятся в
`src/.local/draft-generation-labels-20261121/`.

В **1.2611.21.10-alpha** Full Transfer проверяет входы заранее и копирует их
в частный каталог запуска под `%TEMP%\TrueMoon.Tales\Studio\FullTransfer`.
В `.local/FullTransfer.v1` хранятся снимки подготовки и квитанции. После
проверки MP4 backend публикует файл `video/FullTransfer.ft-….mp4` и в одной
ревизии добавляет дубль с относительной ссылкой `@project/video/…`, SHA и
связью с черновиком. При следующем входе с правом записи готовый результат
можно зарегистрировать по квитанции без повторного запуска воркера.
Ранее зарегистрированные дубли сохраняют свои ссылки на `Production`.

Команда «Удалить дубль…» просит подтверждение и проверяет ссылки таймлайна,
звука, других дублей и ассетов. После проверки актуальной ревизии, SHA и
разрешённых корней backend записывает удаление и перемещает видео в Корзину
Windows. При отказе Windows файл сохраняется и интерфейс предлагает повторить
перенос. Запись удаления защищает от повторной регистрации этого задания.

Целевой Debug-прогон дал 10 пройденных тестов. Полный Release-прогон .NET 11
дал 869 пройденных, 5 пропущенных и 0 упавших тестов.
`FullTransfer_FromRaster_StagesRunsStopsRecoversAndRegistersAtMostOnce`
проверил изолированные входы, автоматическую публикацию, отмену запуска,
восстановление без повторной генерации, подтверждение удаления и Корзину
Windows. `BackendTakeRemovalTests` проверили ссылки из монтажа, звука,
других дублей и ассетов, а также отказ при подмене файла.
TRX и raster сохранены в `src/.local/full-transfer-storage-20261121/`.
Генерация проверена на управляемой фикстуре ComfyUI.

<a id="studio-review-temp"></a>
## Временный MP4 рабочего просмотра и аниматика, 21.11.2026

В **1.2611.21.9-alpha** первая принятая подготовка создаёт каталог backend-сеанса
в `%TEMP%\TrueMoon.Tales\Studio`. Следующая подготовка заменяет предыдущий
результат. При штатном завершении Studio дожидается воркера и очищает каталог.
Запуск EXE удаляет остатки после сбоя, когда блокировки сеанса и воркера
освобождены. CPU-экспорт по-прежнему публикует MP4 и сохраняет квитанции
в `exports_root`. Просмотр и экспорт используют общий лимит CPU-воркеров.

В рабочем окружении `.studio-state` и `.studio-cache` перенесены в `State`
и `Cache` под `%LOCALAPPDATA%\TrueMoon.Tales\Studio`. Сверены SHA-256 реестра,
четырёх файлов недавних проектов и файла аудиокэша. Прежний каталог
`.studio-exports` отсутствовал, для будущих результатов создан `Exports`.
Основной и прежний профиль в AppData переключены на новые корни.

Целевой Debug-прогон дал 14 пройденных тестов. Полный Release-прогон .NET 11
дал 863 пройденных, 5 пропущенных и 0 упавших тестов. TRX и raster сохранены
в `src/.local/review-temp-20261121/`.

| Проверка | Сценарий |
|---|---|
| Создание по требованию, отмена и штатная очистка | `WorkingReview_CancelsAndCleansItsPrivateJobWithoutChangingProject` |
| Очистка только осиротевших сеансов | `Cleanup_RemovesAbandonedSessionsAndPreservesAnActiveOwnerAndUnrelatedFiles` |
| MP4 рабочего диапазона и полного аниматика через raster и IPC | `RangeReview_FromRaster_PreservesProjectCoordinatesAndMatchesFullExport`, `Animatic_RasterPlaysFullTimelineWithVideoStillCardGapAndTemporarySound` |
| Принудительное завершение backend, очистка на новом запуске и сверка SHA обычного MP4 | `WorkingReview_AfterBackendCrash_NextLaunchRemovesOrphanAndKeepsExport` |

<a id="studio-single-window"></a>
## Один оконный хост для Studio, 21.11.2026

При обычном запуске единственный хост Alloy показывает «Проекты»,
просмотр или редактор. Открытие по папке, создание, обновление формата и
«К проектам» меняют содержимое этого окна. Конфигурация `ui.json`
хранит общий размер рабочего окна. Прежний размер обозревателя используется
как начальное значение для существующего профиля.

У проекта свой граф Cobalt и процесс Mithril. При уходе Studio завершает
воспроизведение и применяет подтверждения черновика и активного экспорта.
Представление отсоединяется на потоке UI до остановки его backend.
Следующий проект открывается после освобождения права записи.

В UiSession и CPU raster с реальным IPC проверены переходы к просмотру,
миграция и открытие редактора в том же корне, возврат к списку, активный
экспорт и переход ко второму проекту. Сверены размер окна, завершение
backend-процессов и исходные байты в истории. Запуск пустого рабочего
пространства создаёт `Project.studio` и открывает редактор в том же хосте.
Итоговый Debug-прогон `net11.0` дал 861 пройденный тест, 5 пропущенных,
0 ошибок. TRX и raster находятся в `src/.local/single-window-20261121/`.
Системный HWND и положение при переходах входят в
[Windows-приёмку](Plan.md#studio-single-window).

<a id="studio-viewer-format-upgrade"></a>
## Обновление формата из просмотра, 21.11.2026

Для проекта schema1, открытого из «Проектов» с разрешением записи,
просмотр предлагает обновить формат и открыть редактор. Подтверждение
показывает папку, ревизию и сохранение исходного JSON в истории.
Операция использует снимок просмотра и проходит через существующие
проверки ревизии, SHA и writer. После подтверждённой миграции Studio
завершает сессию просмотра и открывает редактор новой ревизии.

В raster/IPC проверены Escape до записи, сохранение исходного JSON в
истории, освобождение сессии просмотра и передача writer редактору.
Проверены запрет записи, занятый writer, изменение SHA при той же ревизии
и подсказка повторить открытие через список после сбоя старта редактора.

CLI проверил отдельно скопированный JSON Клэр. Ревизия 55 перешла в 56
со schema2. Сверены ID проекта и 55 источников, SHA исходного файла и
он же в записи истории, повторное открытие мигрированной копии.
Полный Debug-прогон `net11.0` дал 859 пройденных, 5 пропущенных и 0 ошибок.
После уточнения текста подтверждения повторены 34 целевых теста.
TRX и raster находятся в `src/.local/viewer-upgrade-20261121/`.

Следующая часть этапа — перенос навигации в один оконный хост.
[План](Plan.md#studio-single-window).

<a id="studio-viewer-upgrade-discoverability"></a>
### Команда обновления формата на стартовом экране, 21.11.2026

Для schema1 в списке видна команда «Обновить формат…», в просмотре —
«Обновить формат и открыть редактор». Статус просмотра берёт права из
повторной проверки при открытии. Если запись запрещена, команда отключена
и рядом указана настройка `project_write_roots`. Миграция запускается
после подтверждения и сохраняет исходный JSON в истории.

31 целевой тест в Release проверил запуск и экран проектов. В UiSession
с настоящим backend через Enerit проверены открытие из списка и по папке,
выдача и отзыв права после выбора, а также переход к редактору после
подтверждения. TRX и снимки находятся в `src/.local/picker-migration-20261121/`.

<a id="studio-ui-preferences"></a>
## Профиль настроек интерфейса, 21.11.2026

Отдельный профиль `%LOCALAPPDATA%\TrueMoon.Tales\Studio\ui.json` использует
схему и стандартный JSON-источник TrueMoon. Профиль создаётся при сохранении
настроек. Команда меню «Вид» записывает тему через `IConfigurationWriter`
и загружает новый снимок через `IConfigurationReloader`. Argentis применяет
тему к содержимому и рамке редактора.

Alloy сообщает логический размер окна. При закрытии сохраняется последний
обычный размер для обозревателя, редактора или просмотра. Новый App
применяет его при создании окна. Некорректный профиль оставляет стандартные
настройки. Роли backend и CLI используют профиль рабочего пространства.

В UiSession и CPU raster проверены команда темы, перерисовка рамки,
сохранение и повторное открытие. Сценарий изменения размера включает
развёрнутое окно. Тесты профиля проверяют первый запуск, ошибку чтения и
`StartupOnly`. Команда CLI прочитала Клэр на ревизии 55. SHA проекта
и конфигурации совпали, профиль интерфейса остался в исходном состоянии.
Целевой прогон дал 51 пройденный тест. Полный Debug-прогон `net11.0`
с CPU-медиа, IPC и raster дал 855 пройденных, 5 пропущенных и 0 ошибок.
TRX и raster находятся в `src/.local/ui-preferences-20261121/`.

<a id="studio-projects-folder-settings"></a>
## Сохранение профиля и папка проектов, 21.11.2026

На экране «Проекты» настройка «Папка проектов» показывает текущий
`projects_root`. После сохранения выбранной существующей папки список
перечитывается. Создание и восстановление используют новый корень,
который передаётся новым сессиям через профиль. При необходимости патч
добавляет право записи для выбранного дерева. Недавние открываются по
сохранённым путям в разрешённых корнях.

`IConfigurationWriter` передаёт патч адаптеру JSON v1. Адаптер проверяет
кандидата целиком, сверяет прочитанный профиль, записывает временный файл
рядом с ним и заменяет исходный. Изменение папки в действующем App помечено
`StartupOnly`. Обозреватель загружает сохранённое значение при перечитывании,
новый backend получает его при запуске. Ошибка записи или внешнее изменение
оставляют введённый путь в форме.

В UiSession и CPU raster проверены запись, обнаружение проектов в новой
папке, создание `Project.studio`, недавние, конфликт и отмена по Escape.
Проверены отклонение пересечения с каталогом состояния и сохранность
остальных полей JSON. Web принял записанный на изолированной копии профиль,
повторное сохранение того же пути дало тот же SHA-256.
Целевой прогон `net11.0` дал 32 пройденных теста. Полный Debug-прогон дал
846 пройденных, 5 пропущенных и 0 ошибок. Пройдены 9 тестов путей Python.
Протоколы и raster находятся в `src/.local/workspace-settings-20261121/`.

<a id="studio-projects-folder-focus"></a>
### Возврат фокуса после смены папки проектов, 21.11.2026

При выбранном проекте сохранение пути вызывало `Element cannot receive focus`.
После закрытия формы обозреватель пытался сфокусировать строку в списке,
который был отключён на время чтения каталога. При начале чтения Studio
теперь сбрасывает запрос фокуса к старой строке. Если выбранный проект
присутствует в новом списке, фокус возвращается его новой строке.

UiSession и CPU raster воспроизвели исключение до исправления. После него
прошли все 25 тестов обозревателя в Release и целевой сценарий в Debug.
Сценарий проверяет новый корень, недавние проекты, фокус выбранной строки
и сохранность прежнего проекта. Полный Release-прогон с CPU-медиа и IPC
дал 904 пройденных, 5 пропущенных и 0 ошибок. Из-за нехватки места на `E:`
для полного прогона raster использовал временные файлы в `%TEMP%`.
TRX и снимки целевых проверок находятся в `src/.local/project-picker-focus-20261121/`.

<a id="studio-workspace-profile"></a>
## Чтение и проверка профиля через TrueMoon, 21.11.2026

Studio **1.2611.21.4-alpha** использует профиль и схему из текущего
пакета TrueMoon **1.2611.17.1-alpha**. Адаптер связывает поля плоского
JSON v1 с типами TrueMoon. Настройки backend доступны через
`IConfigurationReader`. Обозреватель использует один снимок на операцию.
Общая схема применяется к проектному доступу, медиа, экспорту, восстановлению
эпизода и подготовке Full Transfer. Сохраняются корни чтения и записи,
относительные пути, aliases и проверка ссылок.

Целевые тесты проверили копирование снимков и отказ при неверной версии,
дубликатах ключей, неверных типах и неполных aliases. CLI отклонил неверный
профиль до запуска backend. Действующий `config.json` принят CLI и Web.
Клэр и опенинг прочитаны через Mithril/Enerit со schema1 и ревизиями 55 и 1.
SHA профиля и обоих файлов проектов совпали до и после проверки.
Итоговый Debug-прогон `net11.0` с реальным backend, CPU-медиа и raster
дал 842 пройденных, 5 пропущенных и 0 ошибок. Пройдены 9 тестов путей
Python. Отчёты и raster находятся в `src/.local/workspace-profile-20261121/`.

Сохранение плоского v1 через `IConfigurationWriter` и настройка папки
описаны в [результатах следующего этапа](#studio-projects-folder-settings).

<a id="studio-appdata-namespace"></a>
## Путь профиля AppData и план конфигурации TrueMoon, 21.11.2026

EXE, PowerShell launcher и прямой запуск Web выбирают
`%LOCALAPPDATA%\TrueMoon.Tales\Studio\config.json`. Если файл отсутствует,
используется `Studio.config.local.json` в той же папке, затем профиль с
прежним именем в `%LOCALAPPDATA%\TrueMoon\Tales Studio`.
Явный профиль и переменная окружения сохраняют приоритет.

На рабочей машине профиль скопирован в `config.json` с совпадающим SHA-256. Два недавних
проекта скопированы под ключом нового пути в том же `state_root`. SHA-256
файла недавних и реестра совпали с исходными. Прежний профиль сохранён.

Debug `net11.0` с собранным EXE, 20 тестов запуска и выбора проектов без
ошибок и пропусков. Пройдены 9 тестов путей Python. Прямой `app.py --check`
и PowerShell 7 проверены с прежним именем и с `config.json`. Также проверены
приоритет переменной окружения и явного аргумента launcher. CLI прочитал
Клэр и опенинг через новый профиль, SHA файлов проектов совпали до и после.

Переход на конфигурацию TrueMoon записан в план. Правило повторного
использования пакетов и развития общих возможностей закреплено в
инструкциях Studio. [Этапы](Plan.md#studio-truemoon-configuration) ·
[Инструкции](AGENTS.md#ограничения-truemoon-и-заявки-владельцам-модулей).

<a id="studio-project-file"></a>
## Открытие и создание `Project.studio`, 21.11.2026

Новые проекты и восстановленные копии эпизодов получают `Project.studio`
с JSON внутри. Обозреватель и CLI EXE открывают папку или указанный `.studio`.
Поддержаны единственный именной `.studio` в корне и прежние
`Studio.project.json` в корне или `Production`. При нескольких файлах
обозреватель и CLI показывают конфликт, HTTP отвечает `409 project_file_conflict`.
В ZIP версии 1 сохраняется прежнее имя записи. Запись и recovery используют
путь выбранного файла. Открытие сохраняет ревизию и имя.

На копии Клэр проверены папка и конкретный `Claire.studio`, отказ для
отсутствующего имени и конфликт после добавления второго файла. Миграция
копии сохранила имя и ID, подняла ревизию с 55 до 56 и добавила побайтный
исходный JSON в историю. Оригиналы Клэр и опенинга открылись из Videos под
прежними именами с теми же SHA. Перестройка их папок остаётся отдельной
[задачей](Plan.md#studio-videos-project-layout).

Полный Debug-прогон — 830 пройдено, 5 пропущено, 0 ошибок. Прошли 333
теста Python/Web и 13 проверок QA. QA прошёл при повторе после отказа
доступа к `session.json` во время ожидания остановки. Доказательства
находятся в `src/.local/project-studio-file-20261121/`.

<a id="studio-project-discovery"></a>
### Автоматический поиск и файл Клэр, 21.11.2026

Studio **1.2611.21.21-alpha** добавляет подпапку `projects_root` при наличии
`Project.studio` или именного `.studio` в корне. Прежний
`Studio.project.json` может лежать в корне или в `Production`. Для записей
из реестра и недавних сохраняется диагностика отсутствующих файлов.
Конфликт нескольких файлов виден в списке.

Активный файл в Videos переименован в `Clair/Project.studio`. Переименование
опубликовано отдельным коммитом `2511491` в `origin/main` Videos. SHA-256
совпал с исходным. Release EXE с действующим профилем открыл проект по папке
и по файлу, вернув ID `claire`, схему 1 и ревизию 55.

32 целевых теста в Release прошли. Сценарий
`Catalog_AutomaticDiscoveryRequiresAProjectFile` проверил обычные папки,
папку с именем файла, журнал без проекта и все поддерживаемые имена файлов.
В полном Release-прогоне поставки прошли 908 тестов, 5 пропущено,
ошибок нет. TRX и снимки находятся в `src/.local/project-discovery-20261121/`,
отчёт полного прогона — `delivery-release.trx`.

<a id="studio-repository-layout"></a>
## Структура репозитория и проверка поставки, 21.11.2026

Python/Web со статикой и тестами находится в `legacy/web/`. CPU-воркер и общие
модули модели и рендера перенесены в `workers/export/`, генерационные профили
и исполняемые шаблоны в `workers/full-transfer/`, QA и инструменты в `tools/`.
Команды `Start-Studio.cmd`, `Start-Studio.ps1`, `app.py` и `studio_agent.py`
сохранили прежние точки входа. Старые ссылки в `profiles_root` и снимках
Studio разрешаются по новым путям с прежними проверками прав и SHA.

Из чистого дерева **1.2611.20.13-alpha** выполнены restore из локальных
источников, Debug/Release и локальный `dotnet publish`. В поставке сверены
21 путь CPU-воркера и SHA всех 10 файлов Full Transfer с предыдущей сборкой.
Опубликованный EXE прочитал Клэр и опенинг из Videos через профиль AppData.
SHA исходных JSON совпали. Проверки Windows QA запускали управляемый Web-сервер
на фикстуре и подтвердили остановку принадлежащих сессии процессов.

Полный Release-прогон с опубликованным backend: 826 прошли, 5 пропущены,
0 ошибок. В числе пройденных — рабочий просмотр, CPU MP4, Full Transfer на
фикстурах, отмена и восстановление. Прошли 333 проверки Python/Web,
162 проверки JavaScript и 13 проверок жизненного цикла QA. PowerShell 7
проверен через `app.py --check` с AppData, переменной окружения и `-Config`.
Доказательства и локальная поставка находятся в `src/.local/repo-layout-20261121/`.

<a id="studio-appdata-open-existing"></a>
## Профиль AppData и открытие по папке, 21.11.2026

Studio **1.2611.20.12-alpha**. EXE и PowerShell launcher используют
`%LOCALAPPDATA%\TrueMoon\Tales Studio\Studio.config.local.json`. Явный
профиль и `TRUE_MOON_STUDIO_CONFIG` сохраняют приоритет. В Git остался
переносимый шаблон с локальными каталогами.

Локальный профиль перемещён в AppData. Относительные корни пересчитаны,
реестр остался в прежнем `state_root`. Две записи недавних перенесены под
новым ключом с тем же SHA-256. Исходные байты конфига сохранены в AppData
как `Studio.config.local.before-appdata.json`.

Из списка и формы создания доступно «Открыть существующий проект». Полный
путь проверяется по `amv_root`, `projects_root` и действующим правилам записи.
Проверены ввод пути в кавычках, Enter, Escape, отсутствие файла,
запрещённый путь и конфликт расположений JSON. После успешного открытия
проект появляется в недавних.

Клэр (schema1, ревизия 55) и опенинг (schema1, ревизия 1) открыты по папкам
оригиналов из Videos в raster-хосте с реальным Mithril/Enerit. Хэши JSON и
файлов истории до и после совпали. Сессии чтения не получали writer. Для
проверки открытия использован отдельный `state_root` с теми же правами на
проекты и материалы, чтобы сохранить порядок персонального списка.

PowerShell 7 прошёл проверку AppData, выбора профиля через окружение и
приоритета `-Config` через `app.py --check`. Целевой Debug-прогон с Videos
дал 19 пройденных тестов. Полный Debug-прогон `net11.0` дал 826 пройденных,
5 пропущенных, 0 ошибок. Ещё 18 тестов Python для путей рабочего пространства
прошли. Протоколы, raster и TRX находятся в `src/.local/appdata-picker-20261121/`.

<a id="studio-default-launch"></a>
## Запуск Studio без аргументов, 21.11.2026

Studio **1.2611.20.11-alpha**. При запуске EXE без аргументов проверяются
`TRUE_MOON_STUDIO_CONFIG` и `Studio.config.local.json` рядом с EXE или в
рабочей копии. Без них Studio создаёт персональную конфигурацию в
`%LOCALAPPDATA%\TrueMoon\Tales Studio`.

При наличии проектов открываются «Недавние» и «Доступные». В пустом
рабочем пространстве с разрешением на запись Studio создаёт «Без названия»
с размером 1280 × 736 и частотой 24 кадр/с и открывает его в редакторе.
При недоступной записи стартовый экран показывает причину. Явная команда
`--projects --config` открывает список проектов напрямую.

В тестовом хосте Debug проверены старт в редакторе через реальный
Mithril/Enerit, пустой таймлайн, повторный запуск с проектом в недавних и
отказ создания за пределами разрешений. Отдельно проверены приоритет
конфигурации и код 2 для неполной явной команды. Полный Debug-прогон
`net11.0` — 819 пройдено, 5 пропущено, 0 ошибок. TRX и raster находятся
в `src/.local/startup-20261121/`.

Исправлена сборка окна «Проекты». Alloy проверяет пользовательскую рамку
при `App.Build`. Теперь окно задаёт `Decorated = false` и сохраняет
минимальный размер 740 × 480. Новый тест через штатную сборку
`HostedUiWindow` воспроизвёл `Custom chrome requires Decorated=false` до
исправления. После исправления целевой Debug-прогон дал 30 пройденных
тестов без ошибок и пропусков. TRX находятся в `src/.local/picker-chrome-20261121/`.

<a id="studio-picker-read-only"></a>
### Открытие проекта для чтения

Кнопка «Открыть» ведёт в окно просмотра для schema1 и для schema2,
когда чтение разрешено, а запись недоступна. В этом окне видны ревизия,
источники, дубли и сценарные сегменты. При доступной записи для schema1
рядом остаётся явная команда «Миграция…». Права проверяются перед запуском,
а чтение сверяет SHA выбранной ревизии при первом открытии.

С активным `Studio.config.local.json` все три записи реестра читаются как
schema1 и открываются только для чтения. Сверены их SHA. На изолированных
проектах прошли выбор строки, открытие окна через Mithril/Enerit и возврат
в недавние. Сверены проект и история, writer lease при просмотре не появлялся.
Полный Debug-прогон — 824 пройдено, 5 пропущено, 0 ошибок. Протоколы и raster
сохранены в `src/.local/picker-read-only-20261121/`.

<a id="studio-clair-picker-schema2"></a>
### Заголовок окна «Проекты» и копия Клэр в редакторе

В сборке **1.2611.20.11-alpha** окно «Проекты» включает `NativeDrag`
для своей рамки. Проверка сборки окна сверяет параметры Alloy.

На отдельной копии Клэр выполнена явная миграция из списка проектов.
Проект `claire` перешёл со schema1, ревизия 55, на schema2, ревизия 56.
Конфигурация разрешает запись в `Projects/Clair` внутри копии. Сохранены
55 источников, 62 дубля, 2 окна монтажа и пустой таймлайн. К 54 снимкам
истории добавлен побайтный исходный JSON. SHA оригинала и 115 медиа
сверены. Все зарегистрированные медиа разрешились в файлы копии.

По команде «Открыть» в raster-хосте загрузился основной редактор с
реальным backend, получен кадр `CL-000A`. Writer удерживался до возврата
к списку, затем освободился. Проект появился в недавних на ревизии 56.
17 целевых Debug-тестов прошли. Конфигурация, снимки и TRX находятся в
`src/.local/clair-schema2-20261121/run01/`.

<a id="studio-ui11-chapter14-episode"></a>
## UI-11 — контрольный эпизод главы 14 и восстановление, 21.11.2026

Studio **1.2611.20.10-alpha**, Enerit protocol30. Фрагмент финального привала
идёт от появления духов огня до мысли Рэя о Рин. Взяты строки 489–505,
507–567 и 603–657 одной версии главы. Обмен о фляге опущен, слова выбранных
реплик и рассказчика взяты из текста главы. Для временной озвучки выбраны
русские голоса Windows OneCore PavelM и IrinaM. Сохранены 60 версионированных
записей с SHA и связанными субтитрами.

| Сцена | Начальный кадр |
| --- | ---: |
| Молодые духи огня | 0 |
| Дело Лайтера | 1366 |
| Зачем Свету чужая боль | 4053 |
| Часы Эйко | 5399 |
| Мысль о Рин | 6238 |

В аниматике использованы готовый восьмисекундный дубль `CH14-001A`,
опоры и карточки. MP4 полностью декодирован: **6718 кадров при 24 кадр/с,
4:39,9**, 896 × 516, H.264/AAC, стерео 48 кГц. Сверены интервалы всех
60 субтитров и выборочные кадры с кириллицей. PCM каждого речевого
фрагмента сопоставлен с исходной записью. На стыке 6237/6238 сохранена
та же опора, тиканье переходит границу по непрерывному участку WAV.
Проверка звука проводилась по PCM, оценка произношения и исполнения
остаётся авторской приёмкой.

Изолированная копия короткого пилота прошла с ревизии 78 до 191.
Диагностика показала 0 технических ошибок, 4 из 4 оформленных стыков и
4 окна с карточками или опорами без видеодубля. Из ZIP восстановлены
ревизия 191, 190 записей истории и 72 файла материалов. Сверены точные
байты проекта, история, SHA ресурсов и повторный MP4. Studio открыла
главу и стыки из восстановленной папки. Повторный рендер читал медиа
из неё и совпал с исходным MP4. Прошли три целевые проверки сборки,
рендера и восстановления. Сверены 102 входных файла.

- SHA-256 текста `C97C8FA1950F6C6FBC67AF68B96C57037B121D6AD2A10A585E6BDA63CA1001EF`
- SHA-256 проекта `24DE95720538004E0F5995DD80A39DCBA3674B61CA51B2D6C1C84251027345A8`
- SHA-256 обоих MP4 `7702B4DEC8B62101A7690001FE2BA0CB57CDB4AAA5DF7560EB190DEF06ECFA78`
- SHA-256 ZIP `4AE5219CEB9521574DB435DC1D362B91B0C1A57FFC00B2CF1D5C58B81BD9849A`

Локальный комплект `src/.local/ui11-episode-20261121/run03/` содержит
`Chapter14-Episode.mp4`, ZIP, `Restored.mp4`, решения по монтажу, отчёт
`MediaAcceptance.json`, контактные листы, raster и TRX.

<a id="studio-ui11-pilot48"></a>
## UI-11 — контрольный аниматик главы 14, 21.11.2026

Studio **1.2611.20.10-alpha**, Enerit protocol30. Изолированная копия
пилота прошла с ревизии 72 до 78 через единственный writer. Сохранены
четыре окна, два участка дубля `CH14-001A`, все дорожки и 71 прежний
снимок. В копии 77 записей истории. Сверены 98 исходных и скопированных
файлов, включая версию текста и медиа.

| Кадры проекта | Решение |
| --- | --- |
| 0–287 | Четыре карточки лагеря, в том числе завод и закрепление часов |
| 288–671 | Пять карточек замера и возвращения к заставе |
| 672–959 | Привал с выбранным дублем, временной речью и опорами |
| 960–1151 | Опора `CH14-001B` удерживается до кадра 1031. С 1032 — карточка «Услышать её голос» и тишина после тиканья |

В раскадровке открываются обе стороны 959/960 без паузы и отображаются
входное и выходное состояние часов. В MP4 верхние 74 % обоих кадров
совпали после декодирования. На кадре 959 виден последний субтитр,
на 960 он снят. Проверены включение и снятие всех субтитров
на полуоткрытых интервалах `[686, 726)`, `[798, 844)` и `[918, 960)`
и SHA выбранных записей рассказчика v2 и двух реплик v1.

MP4 полностью декодирован. Длительность 48 с, 1152 кадра при 24 кадр/с,
896 × 516, H.264/AAC, стерео 48 кГц. PCM совпал побайтно с прежним
миксом по 2 304 000 отсчётов на канал. После стыка корреляция с исходным
тиканьем составила 0,99994. Звук проверен по PCM из MP4 и при перемотке
через Enerit. Прослушивание на звуковом устройстве входит в нативную приёмку.

Проверка готовности показала 0 технических ошибок, 3 из 3 оформленных
стыков и 4 ожидаемых замечания для аниматика: три окна без видеодубля
и длительность меньше трёх минут. Прошли две целевые проверки записи,
повторного открытия, raster и CPU-рендера. Материалы временные. Отдельно
проверен [эпизод на 4:39,9](#studio-ui11-chapter14-episode).

- SHA-256 проекта `BD48B30ECEE0679DD71F0185A003D70D32EEB0150DE136CB8286C665E96511F8`
- SHA-256 текста `C97C8FA1950F6C6FBC67AF68B96C57037B121D6AD2A10A585E6BDA63CA1001EF`
- SHA-256 MP4 `494213F9FEF2735D0080A40FA50CDF52A4EBA9BB1135C5D710D7C13C9918D622`

Локальный комплект `src/.local/ui11-pilot48-20261121/run02/` содержит
`Chapter14-Pilot48-Control.mp4`, `EditDecision.json`, `MediaAcceptance.json`,
контактные листы, raster и TRX.

<a id="studio-ui11-episode-archive"></a>
## UI-11 — архив и восстановление эпизода, 20.11.2026

Studio **1.2611.20.10-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol30.
Команды `--archive-episode` и `--restore-episode` сохраняют и восстанавливают
редакторский снимок schema2. ZIP содержит точные байты проекта и истории,
материалы текущей ревизии и манифест с SHA-256. Восстановление проверяет
архив до публикации отдельного каталога и выдаёт конфигурацию Studio
со ссылками на извлечённые материалы. [Команды и формат](API.md#episode-archive).

На копии пилота главы 14 восстановлена **ревизия 72**. Сверены байты проекта,
71 снимок истории и 11 файлов материалов, включая главы, опоры, видео и
версии речи. Studio открыла восстановленный монтаж, прочитала привязку главы
и получила прежний результат проверки готовности. Аниматик восстановленной
копии содержит **1152 кадра при 24 fps** и совпал по SHA-256 с аниматиком
до архивации. Проверены кадры 803/804 и 959/960 и PCM речи после перемотки.
Рендер использовал материалы из восстановленного каталога.

На синтетической копии проверены повторное восстановление в отдельный
каталог, устаревший SHA проекта, изменение закреплённого материала,
несовпадающий SHA ZIP, повреждённая и лишняя запись. Отказ не оставляет
частично восстановленного проекта. Целевой прогон с пилотом — 5 пройдено.
Release .NET 11 — 814 пройдено, 5 пропущено, 0 ошибок. ZIP, восстановленный
MP4, TRX и raster сохранены в `src/.local/ui11-archive-20261120/`.

Архив покрывает текущие редакторские материалы. Исторические JSON сохраняются
побайтно. Файлы, нужные только старым ревизиям, лежат за границей формата.
Этот же формат проверен на [эпизоде на 4:39,9](#studio-ui11-chapter14-episode).

<a id="studio-ui11-episode-readiness"></a>
## UI-11 — проверка готовности эпизода, 20.11.2026

Studio **1.2611.20.9-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol30.
В панели «Проблемы» режим «Эпизод» показывает хронометраж, сколько окон
содержат клип с выбранным видеодублем, сколько соседних сцен имеют
записи входа и выхода и сколько включено версионированных речевых событий.
Технические ошибки монтажа считаются отдельно от замечаний к эпизоду.
Ориентир 3–5 минут, отсутствие видео, речи или описания перехода
попадают в замечания. Титры, звуковые файлы и субтитры проходят
прежнюю техническую проверку. Кнопка «К стыку» открывает нужную пару
окон в раскадровке с проверкой ревизии и SHA.
[Инструкция](src/WindowDesign.md#workspace-episode-readiness) ·
[Контракт](API.md#episode-readiness).

На изолированной копии пилота главы 14 с озвучкой, ревизия **72**,
получено **0 технических ошибок, 5 замечаний**. Хронометраж — 48 с
(1152 кадра при 24 fps), выбранное видео есть в одном из четырёх окон,
описаны два из трёх стыков, включены три речевых события. Окна на кадрах
0, 288 и 960 пока используют черновое представление. Из замечания открыт
стык 959/960. Сверены SHA 159 файлов проекта, истории и исходных материалов.

В сквозной проверке на контрольном проекте проверены режимы «Монтаж» и
«Эпизод», отказ устаревшей ссылки, переход к стыку и повторная проверка
после сохранения связки и речи. Проверка не создаёт задания и не меняет
сохранённый монтаж или историю. Рамки хронометража проверены на граничных
кадрах. Узкий прогон с пилотом — 13 пройдено. Release .NET 11 —
810 пройдено, 5 пропущено, 0 ошибок. Результаты и CPU raster в
`src/.local/ui11-readiness-20261120/`.

Архив и восстановление пилота проверены [отдельным этапом](#studio-ui11-episode-archive).
Продолжение — [контрольный эпизод на 4:39,9](#studio-ui11-chapter14-episode).

<a id="studio-ui10-interchange"></a>
## UI-10 — передача монтажа во внешний редактор, 20.11.2026

Studio **1.2611.20.8-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol29.
«Экспорт MP4 → Монтаж XML» публикует `Timeline.xml` и `Report.json`
одним каталогом в `exports_root`. XML использует Final Cut Pro 7 `xmeml` v4
и ссылается на оригиналы. Отчёт содержит точную ревизию, SHA проекта и XML,
размер и FPS, исходные монтажные координаты и замечания по совместимости.
Сборка файла идёт по сохранённой ревизии без задания MP4 и изменения проекта.
[Инструкция](src/WindowDesign.md#workspace-interchange) · [Контракт](API.md#timeline-interchange).

На изолированном контрольном проекте с 72 кадрами при 24 fps проверены
экспорт через настольный UI и штатный импортёр XML установленного OpenShot
4.1.1. В редакторе совпали позиции, входы и выходы четырёх размещений на
трёх дорожках. Он сохранил громкость музыки 0,35 и речи 0,6, тишину
на одном видеоклипе и ключи обоих затуханий через чёрный. Оригиналы с
кириллическими именами прочитаны по экспортированным URI. Studio отклонила
неактуальный SHA, а байты исходников, проекта и истории остались прежними.

Для импорта профиль OpenShot выставлен вручную по XML. Импортёр пропускает
маркеры, поэтому они остаются в XML и отчёте. Титры, субтитры и клипы с
изменённой скоростью или дробной обрезкой остаются в отчёте. Для ручной
сверки границ и пауз отчёт хранит полную длину шкалы. Использован
штатный импортёр и хранилище OpenShot без видимого окна. Другие редакторы
и финальный рендер из OpenShot в этой проверке не запускались.
[Руководство OpenShot](https://www.openshot.org/static/files/user-guide/import_export.html).

Release .NET 11 — 800 пройдено, 5 пропущено, 0 ошибок.
TRX, raster и подтверждение импорта `OpenShot-check/OpenShot-import.json`
сохранены в `src/.local/ui10-interchange-20261120/`.

<a id="studio-ui10-selective-proxies"></a>
## UI-10 — выборочные прокси, 20.11.2026

Studio **1.2611.20.7-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol28.
В библиотеке в разделе «Прокси» для выбранного дубля доступны подготовка
прокси 4K, ручная подготовка для широкого H.264, проверка состояния,
отмена и возврат к оригиналу. Оба режима запускаются явно. Режим 4K проверяет
размер от 3840 × 2160 и GOP от двух секунд, ручной режим поддерживает
H.264 шириной от 1920 пикселей. Профиль создаёт MP4 H.264 шириной 960
пикселей с GOP до 12 кадров и копирует аудиопотоки.

Прокси привязан к ID ассета и SHA оригинала. Studio сверяет число
кадров, FPS, метки времени и аудиопакеты перед публикацией. Выбор хранится
в `cache_root/StudioProxies.v1` и сохраняется после перезапуска backend.
Перемотка, видеопоток клипа и подготовка рабочего просмотра проверяют
SHA обоих файлов. При отсутствии прокси или изменении оригинала они
читают оригинал. Отдельный экспорт MP4 и точное сравнение кадров читают
исходные ассеты. Проект и история при выборе прокси не записываются.

Сквозная проверка UiSession/CPU raster и Mithril/Enerit использовала
изолированный проект с 4K HEVC Main 10 с длинным GOP и H.264 2560 × 800.
На клипах по 96 кадров с AAC проверены перемотка по таймлайну и выдача
этого же кадра в видеопотоке после seek. Рабочий MP4 подготовлен с двумя
прокси, финальный MP4 — с оригиналами и их SHA. Сверены границы, скорость
и переходы в запросах, аудиопакеты в парах «прокси / оригинал» и SHA
финального MP4. Проверены отказ при устаревшей ревизии, смена выбора,
пропажа прокси и замена оригинала без изменения размера файла. Исходные
данные и история изолированного проекта сохранены.

Release .NET 11 — 799 пройдено, 5 пропущено, 0 ошибок.
TRX и raster сохранены в `src/.local/ui10-selective-proxies-20261120/`.

Подготовка ограничена 1 ГиБ, 36 000 кадрами и CFR с первого кадра в нуле.
Нативное окно и аудиоустройство в этой проверке не использовались.
Повторные измерения производительности с включённым выбором прокси
не выполнялись. [Стендовые замеры](#studio-ui10-proxy-benchmark) ·
[Контракт](API.md#selective-proxies).

<a id="studio-ui10-proxy-benchmark"></a>
## UI-10 — исходники и прокси, 20.11.2026

На Studio **1.2611.20.6-alpha** из коммита `6022bf1` сравнили реальный
исследовательский MP4 `RP02_vs_AC01.SameTimeline.v1` (124 кадра, H.264,
2560 × 800) и его прокси. Для нагрузки 4K использовали один
синтетический фрагмент на 288 кадров в H.264 и HEVC 10 бит с ключевыми
кадрами 0 и 192. Для сравнения подготовили прокси из HEVC.
Все входы имеют 24 fps. Прокси — H.264 шириной 960 пикселей с сохранением
пропорций, ключевым кадром каждые 12 кадров и копированием аудиопотока.
Проекты, исходники и артефакты каждого прогона изолированы.

Замеры через UiSession/CPU raster и Mithril/Enerit. Для каждого варианта
выполнены три запуска, девять перемоток исходника, девять перемоток
готового черновика и одна подготовка рабочего просмотра от кадра 0.

| Вход | Первый кадр редактора, медиана | Перемотка исходника, медиана / максимум | Первый кадр рабочего просмотра с подготовкой | Перемотка готового MP4, медиана |
|---|---:|---:|---:|---:|
| 2560 × 800 H.264 | 465 мс | 591 / 933 мс | 3,13 с | 319 мс |
| Прокси 960 × 300 | 394 мс | 125 / 133 мс | 2,10 с | 323 мс |
| 4K H.264 | 733 мс | 1 436 / 2 710 мс | 17,78 с | 278 мс |
| 4K HEVC 10 бит | 472 мс | 1 847 / 3 571 мс | 15,37 с | 276 мс |
| Прокси 960 × 540 | 365 мс | 112 / 143 мс | 3,82 с | 280 мс |

При открытии последовательного декодера с кадра 144 первый кадр 4K
пришёл за 1,96 с для H.264, 2,62 с для HEVC и 71 мс для прокси.
Следующие 47 кадров 4K отдавались через IPC со скоростью 56–73 кадра/с
без ожидания часов плеера. Старт PCM готового черновика занял
275–355 мс во всех вариантах.

Прокси сначала нужны для произвольного доступа к 4K с длинным GOP и
для подготовки рабочего просмотра таких дублей. Для широких H.264
уровня проверенного исследовательского файла полезен ручной выбор
прокси при частых перемотках. Готовый рабочий MP4 в этой задаче уже
достаточно лёгкий. Для дальнейшего ускорения его перемотки нужен замер
самого пути декодирования MP4. Финальный экспорт и точное сравнение
дублей должны читать оригиналы.

FFprobe подтвердил совпадение кадровой сетки в каждой паре входов
и готовых MP4. Декодированный PCM готовых файлов совпал побайтно
в каждой паре. На девяти соответствующих кадрах каждой пары после
масштабирования до 160 × 90 максимальная средняя ошибка RGB составила
0,84 из 255 для широкого MP4 и 0,62 для 4K HEVC. SHA оригинала,
копий и JSON проектов сохранены. Готовые временные задания освобождены.
Замеры сделаны на одном CPU-стенде и коротких фрагментах.

Манифест, замеры, TRX и отчёты проверки сохранены в
`src/.local/ui10-proxy-benchmark-20261120/`.
[Предыдущие замеры](#studio-ui10-cursor-preview).

<a id="studio-ui10-cursor-preview"></a>
## UI-10 — просмотр от курсора и звуковой буфер, 20.11.2026

Studio **1.2611.20.6-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol27.
«Рабочий просмотр → Смотреть от курсора» готовит до 12 секунд от позиции
курсора с отсечением по последнему монтажному окну. Готовый диапазон
открывается автоматически. Escape запрашивает отмену подготовки или
возвращает из плеера к монтажу.

В плеере готового MP4 «Старт» запускает независимые потоки видео и PCM.
Звук буферизуется с нужного кадра. UI держит очередь до восьми порций
по 32 КиБ и начинает выдачу при накоплении 12 288 отсчётов на канал
(256 мс) или всего остатка, если он короче. Пауза и закрытие отменяют
чтение, а повторный старт открывает поток с текущего кадра.

На изолированной копии Клэр, ревизия 81, 6 046 кадров при 24 fps, проверена
локально опубликованная сборка. Четыре запуска до кадра монтажного клипа
заняли 440–505 мс. Каждый режим рабочего просмотра измерен один раз.

| Замер | Ручной диапазон | От курсора 5784 | Полный проект |
|---|---:|---:|---:|
| Первый кадр с подготовкой | 3,74 с | 3,73 с | 69,90 с |
| От «Старт» до первых PCM | 342 мс | 324 мс | 348 мс |
| Подготовка, первый кадр и старт звука суммарно | 4,08 с | 4,06 с | 70,25 с |
| Перемотка, медиана | 662 мс (5 переходов) | 646 мс (5 переходов) | 644 мс (9 переходов) |
| Старт звука после поздней перемотки | 338 мс (кадр 5920) | 376 мс (5920) | 487 мс (5880) |

В обоих коротких режимах подготовлен тот же диапазон `[5784, 6046)`.
Время старта включает появление кадра потока и получение PCM тестовым
аудиовыходом. В прежнем полном прогоне от открытия готового MP4 до
доступности «Старт» уходило 16,89 с. В этом прогоне от открытия готового
MP4 до первого кадра и PCM при немедленном старте прошло 565 мс.
Основное ожидание полного просмотра по-прежнему приходится на CPU-рендер.

Оба диапазона и полный MP4 совпали по SHA с соответствующими файлами
базового прогона. FFmpeg повторно сверил 12 кадров и 524 000 отсчётов на
канал. Сквозные тесты raster/Enerit проверили отмену подготовки, паузу,
перемотку и точные PCM после перехода. Проверены граница буфера и остаток
в один кадр. Проект, история и входные файлы сохранили SHA, процессы и
временные задания освобождены. В Release прошли **798 тестов**, 5 пропущены.
Физический вывод звука на Windows остаётся отдельной проверкой.

Артефакты сохранены в `src/.local/ui10-cursor-pcm-20261120/`.
[Базовые замеры](#studio-ui10-long-scale) · [Контракт Enerit](API.md#buffered-review-playback).

<a id="studio-ui10-long-scale"></a>
## UI-10 — повторные замеры длинной шкалы Клэр, 20.11.2026

На свежей изолированной копии того же снимка Клэр (ревизия 81,
6 046 кадров при 24 fps, 25 окон, 74 клипа) проверена локально
опубликованная Studio **1.2611.20.5-alpha** из коммита `f4ac673`.
Проверка использовала production View, UiSession/CPU raster, отдельный
backend через Mithril/Enerit и FFmpeg 9.0.2. Три запуска до первого кадра
выбранного монтажного клипа заняли 428–527 мс, медиана 511 мс.

В каждом режиме подготовка измерена один раз. Время до первого кадра и
готовности звука отсчитывалось от нажатия «Подготовить». Готовность звука
определялась по доступности кнопки «Старт» после получения PCM.

| Замер | Диапазон `[5784, 6046)`, 262 кадра | Полный проект, 6 046 кадров |
|---|---:|---:|
| Подготовка CPU MP4 | 3,81 с | 71,90 с |
| Первый кадр с подготовкой | 4,03 с | 72,12 с |
| Готовность звука с подготовкой | 5,06 с | 88,79 с |
| Перемотка после подготовки | 601–684 мс, медиана 629 мс (5 переходов) | 591–713 мс, медиана 624 мс (9 переходов) |

После открытия уже подготовленного полного MP4 первый кадр появился за
222 мс, кнопка «Старт» стала доступна за 16,89 с. Поэтому следующий этап
предпросмотра — быстрый просмотр от курсора и запуск звука с ограниченным
буфером PCM. Для решения о прокси нужен отдельный прогон с тяжёлыми
исходниками. На этой копии перемотка готового MP4 занимает сопоставимое
время в обоих режимах.

Оба MP4 совпали по SHA с предыдущим прогоном того же снимка. FFprobe
подтвердил число кадров, H.264 896 × 516 при 24 fps и AAC 48 кГц стерео.
На 12 соответствующих кадрах максимальная средняя ошибка RGB составила
1,34 из 255. Корреляция декодированного звука на 524 000 отсчётов на канал
составила 0,994. Сверены SHA проекта, истории копии и файлов медиа.
Временные задания освобождены. Нативное окно и вывод на аудиоустройство
остаются отдельной приёмкой.

Замеры, TRX, отчёт FFmpeg и raster-снимки сохранены в
`src/.local/ui10-long-scale-20261120/`.
[Предыдущие замеры](#studio-clair-long-scale) · [Ближайшая очередь](Plan.md#ближайшая-очередь).

<a id="studio-job-snapshots"></a>
## UI-09 — сравнение снимков заданий и выборочная подготовка, 20.11.2026

Studio **1.2611.20.5-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol26.
В «Сценарий и материалы → Зависимости» по двум ID видны точный текст и SHA
промпта, исходная ревизия и опора движения. Для Full Transfer показан
дубль Video 1 с SHA. Для архивного Motion Context показаны сохранённая
связь с предыдущим дублем и SHA latent при наличии в квитанции.

Новую версию можно подготовить по одному из показанных Full Transfer.
Форма наследует параметры, позволяет заменить промпт и выбрать другой
черновик того же источника. Writer проверяет текущие ревизию и SHA проекта
и SHA исходного запроса. Новая версия получает отдельный ID, снимок входов
и квитанцию. Архивные задания Omni.v1.1 доступны для сравнения.

Сквозная проверка `JobSnapshots_FromRaster_CompareArchivedContinuationsAndPrepareOnlySelectedFullTransfer`
использует CPU raster, Enerit, тестовый проект, FFmpeg и CPU-подготовку
на фикстуре профильного worker. Проверены архивные SHA и чтение с
перенесёнными путями, отказ при подмене снимка или чужом проекте,
конфликт ревизии и SHA, отмена формы и повтор того же запроса. Из сравнения
получено ровно одно новое задание с изменёнными промптом и Video 1.
Сверены SHA прежних заданий, файлов ComfyUI/input и точные байты
проекта и истории. В трёх архивных заданиях Клэр отдельно сверены
хеши входных снимков и наличие связи с предыдущим дублем и SHA latent.
Staging, запуск GPU и пакетная очередь в эту проверку не входили.
В итоговом Release-прогоне прошли **795 тестов**, 5 пропущены по условиям
окружения. TRX и raster-снимки сохранены в
`src/.local/ui09-job-snapshots-20261120/`.

[Порядок работы](src/WindowDesign.md#studio-dependencies) · [Контракт](API.md#job-snapshot-comparison).

<a id="studio-dependencies"></a>
## UI-09 — карта изменений между сохранёнными ревизиями, 20.11.2026

Studio **1.2611.20.4-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol25.
В «Сценарий и материалы → Зависимости» текущий снимок можно сравнить с
выбранной ревизией schema2 из `Production/History`. Отчёт показывает
текст главы, действующие назначения эталонов, записанные опоры дублей,
ссылки на черновики финальных дублей, звук и клипы. Из строки можно перейти
к доступной сцене, действию или дублю.

Изменения монтажных входов помечают сборки для сверки. Отчёт показывает
найденные завершённые MP4 выбранного снимка с ID задания и сохранённым SHA.
Смена назначения эталона или привязки текста сама по себе сохраняет
готовые MP4. Чтение сверяет текущие ревизию и SHA до и после сравнения.
Поля проекта, история, снимки дублей и экспортные задания сохраняются.

Сквозная проверка `Dependencies_FromRaster_CompareSavedRevisionsAndKeepOriginalResults`
на изолированном проекте покрывает наследование и переопределение эталона,
смену текста, записи и дубля, переход к дублю в библиотеке, устаревший запрос
и отсутствие снимка. Сверены точные байты проекта, истории, Request.json и
прежнего MP4. Сравнение работает с сохранёнными данными, проверка внешних
файлов по-прежнему выполняется операциями готовности, предпросмотра и экспорта.
Чтение истории с пустым списком разрешений на запись проверено отдельно.
В полном Release-прогоне прошли **794 теста**, 5 пропущены по условиям
окружения. После финальной правки компоновки повторно прошли три целевые
проверки на локально опубликованной сборке. TRX и raster-снимки сохранены
в `src/.local/ui09-dependencies-20261120/`.
[Порядок работы](src/WindowDesign.md#studio-dependencies) · [Контракт](API.md#dependency-comparison).

<a id="studio-voice-subtitles"></a>
## UI-08 — реплики, рассказчик и субтитры, 20.11.2026

Studio **1.2611.20.3-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol24.
В «Дорожках» можно сохранить роль, говорящего, происхождение и версии записи
с SHA-256, выбрать версию и связать с ней субтитр. После изменения записи или
её тайминга список проблем ведёт к событию для сверки субтитра.
[Порядок работы](src/WindowDesign.md#montage-speech) · [Контракт](API.md#montage-tracks).

На изолированной копии четырёхсценного пилота главы 14 добавлены три
речевых события с временными русскоязычными WAV локальных голосов Windows
и тестовым текстом. У рассказчика сохранены две версии, активна вторая.
Две реплики привязаны к действиям. По всем четырём файлам сверены SHA-256.
Пять сохранений через writer добавили пять снимков истории. Ревизия копии
выросла с 67 до 72. Повторное открытие сохранило выбранные версии.
Сверены SHA 74 файлов исходного пилота и его истории.

| Событие | Звук, кадры | Субтитр, кадры |
|---|---|---|
| Рассказчик, версия 2 | `[684, 738)` | `[686, 726)` |
| Реплика 1, версия 1 | `[798, 845)` | `[798, 844)` |
| Реплика 2, версия 1 | `[918, 960)` | `[918, 960)` |

Рабочий просмотр и экспорт MP4 совпали по SHA файла. Через Enerit сверены
14 кадров, включая склейку 803/804 и границу сцен 959/960. FFmpeg полностью
декодировал рабочий просмотр, экспорт и аниматик. Каждый файл содержит
1152 кадра при 24 кадрах/с, H.264 896×516 и AAC 48 кГц стерео. Декодированный
PCM во всех трёх совпал. Корреляция выбранных WAV с речью в миксе после
вычитания фоновых дорожек составила 0,999962–0,999975.

На опубликованном локально Release EXE прошли **792 теста**, 5 пропущены
по условиям окружения. Регрессия `Speech_FromRaster_KeepsVersionsAndRendersVerifiedSubtitle`
проверяет конфликт ревизии, сохранение прежней версии, границы субтитра и
отказ при подмене файла. Отдельная приёмка пилота прошла через raster/Enerit.
MP4, TRX, снимки и `MediaEvidence.json` сохранены в
`src/.local/ui08-voice-20261120/run02/`. Приёмка звука выполнена по PCM.
Авторская запись и проверка через звуковое устройство остаются отдельными задачами.

<a id="studio-full-transfer-run"></a>
## UI-02 — запуск, остановка и сохранение Full Transfer, 20.11.2026

Studio **1.2611.20.2-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol23.
Этап опубликован в `origin/main` коммитом `8a73ac1`.
В библиотеке черновика доступны отдельные команды запуска, чтения статуса,
остановки и сохранения финального дубля. Запуск сверяет `Staged.json`, исходные
и скопированные входы, графы и ревизию проекта. Worker проверяет файлы и среду
Omni.v2 на CPU, затем использует свой сервер на временном loopback-порту.
Запись `Run/Launch.json` закрепляет единственную попытку. Закрытие связи с
backend завершает дерево worker, а повторное открытие читает состояние
без отправки графа. [Операции в Studio](src/WindowDesign.md#studio-full-transfer-run).

Сквозная проверка raster/Enerit использовала настоящий backend EXE,
управляемый runner и сборщик MP4 с изолированными фикстурами ComfyUI.
Проверены пропавший staged-файл, подмена графа, изменение метаданных модели,
отказ при повторном запуске и остановка собственного сервера и драйвера.
После аварийного завершения backend оба процесса вышли, а после открытия
прерванное задание не добавило вторую отправку. Завершённое задание сохранило
проверяемый результат. Сохранение отказало при устаревшей ревизии и при
подмене MP4. Валидный MP4 на 56 кадров, 24 кадра/с, 1280×736 добавлен под
writer одним снимком истории, с исходным черновиком и SHA. Повтор не
создал второй дубль. Монтаж сохранил назначения клипов.

На локально опубликованном Release EXE прошло **791 тест**, 5 пропущены
по условиям окружения. В состав поставки вошли валидатор, сервер, драйвер
и сборщик Omni.v2. TRX и снимки raster сохранены в
`src/.local/ui02-full-transfer-run-20261120/`.
Нативная генерация Omni.v2 на GPU, замеры полного цикла и остановка под
реальной нагрузкой остаются в очереди UI-02.

<a id="studio-full-transfer-staging"></a>
## UI-02 — отдельный staging входов Full Transfer, 20.11.2026

Studio **1.2611.20.1-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol22.
В «Сценарий и материалы → Библиотека» можно открыть подготовленное
задание по `ft-…` и отдельно скопировать входы. Backend сверяет ревизию,
SHA запроса, графы и SHA каждого источника. Файлы публикуются в `input`
из настроенного `comfy_root` без перезаписи. Если все входы прошли
сверку, Studio сохраняет `Staged.json`. [Инструкция](src/WindowDesign.md#studio-full-transfer-staging).

В пилоте PV01 с четырьмя опорами проверены пять копий в изолированном
каталоге ComfyUI. После перезапуска повтор staging восстановил одну
удалённую копию. Остальные файлы, графы Preview, исходники, ревизия 2
и один снимок истории сохранены. Пилот использовал фикстуру метаданных
моделей. Задание сохранило `enqueued: false`.

В Release **791 тест прошёл**, 5 пропущены по условиям окружения. Сквозная
проверка охватывает открытие без записи, устаревшую ревизию, подмену входа,
конфликт имени, сохранение чужого файла и повтор staging. Пилот, снимок и
TRX доступны в `src/.local/ui02-full-transfer-staging-20261120/`. Следующий
этап — ограниченный запуск по `Staged.json`, остановка и восстановление
очереди без повторной отправки.

<a id="studio-full-transfer-prepare"></a>
## UI-02 — CPU-подготовка Full Transfer из настольной Studio, 19.11.2026

Studio **1.2611.19.13-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol21.
В библиотеке выбранный черновик передаётся как Video 1. В форме задаются
порядок и роли Picture, один Guide 0, шестисекционный Ref2VA-промпт, seed
и описание движения. Backend сверяет ревизию и SHA проекта и фиксирует SHA
MP4 и изображений. Поставка запускает только `prepare.py` из Omni.v2 с
PyAV на CPU. Результат содержит API/UI-графы и проверяемые манифесты.
Готовность фиксируется `Prepared.json` после проверки. [Инструкция](src/WindowDesign.md#studio-full-transfer-prepare).

На изолированной копии PV01 с четырьмя авторскими опорами и сохранённым
промптом подготовлены **56 кадров, 24 кадра/с, 1280×736**. Проверены SHA
шести исходных файлов и граф `Video 1 → ref_video_0`, Guide 0 использует
Picture 4. После перезапуска backend вернул прежнюю квитанцию по тому же
запросу при недоступном Python. Ревизия 2 и один снимок истории сохранены.
Проверка подтвердила прежний состав, размеры и времена изменения 316 файлов
`ComfyUI/input`, `staged: false`, `enqueued: false` и отсутствие Submission.

Release — **791 тест прошёл**, 5 пропущены по условиям окружения.
Сквозной тест проверил конфликт ревизии, неверную длину MP4, выход за mount,
исправление промпта в том же черновике, полный `uint64` seed, неизменность
проекта и отказ при изменении запроса или конфигурации задания. Пилот
выполнен через UiSession/CPU raster с опубликованным локально Release EXE.
Артефакты проверки — в `src/.local/ui02-full-transfer-prepare-20261119/run02/`.
Staging, ограниченный запуск и восстановление генерации остаются в UI-02.

<a id="studio-draft-final"></a>
## UI-02 — связь готовых чернового и финального дублей, 19.11.2026

Studio **1.2611.19.12-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol20.
В библиотеке настольной Studio у финала выбирают черновой дубль того же
источника и способ получения. Full Transfer требует 24 кадра/с и то же
число кадров. Прямая генерация хранит черновик для просмотра рядом.
Сохраняются ID дублей и ассетов, пути, метаданные и SHA обоих MP4. У
черновика видны связанные финалы. Сравнение по времени проверяет оба файла
перед выводом кадров. [Инструкция](src/WindowDesign.md#studio-draft-final).

В изолированном schema2-проекте связали готовый черновик PV01 **896×512**
с результатом Full Transfer PV03 **1280×736**. Оба файла имеют 56 кадров
при 24 кадрах/с. Сверили SHA оригиналов и копий, открыли кадр 30 обеих
версий рядом, повторно прочитали пару после остановки backend. Связь
создала одну запись, сравнение сохранило ревизию 4 и её три снимка истории.
Оба дубля исследовательские. [Происхождение PV03](../TrueMoon.Tales.Videos/Research/Results/R-07.PV03.OmniTransfer.Run01/Report.md).

Release — **790 прошли**, 5 пропущены по условиям окружения. Сквозной тест
через raster и Enerit проверил идемпотентность, конфликт ревизии, отказ при
подмене MP4, несовпадающую длительность Full Transfer и отдельный прямой
финал. Прошли 28 Python-тестов существующего воркера на фикстурах, включая
остановку и восстановление без повторной отправки. Связь готовой пары
проверена без GPU. Подготовка, запуск и восстановление Full Transfer из
настольного окна остаются в UI-02. Снимки, TRX и проект проверки — в
`src/.local/ui02-draft-final-20261119/`.

<a id="studio-reference-versions"></a>
## UI-07 — версии эталонов и фактические опоры дублей, 19.11.2026

Studio **1.2611.19.11-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol19.
В «Сценарий и материалы → Эталоны» можно добавить именованный эталон и
зарегистрировать версии PNG/JPEG с SHA-256. Сцены и действия выбирают
версию явно. Действие наследует версию сцены, пока у него нет своей.
Список использований показывает назначения и дубли. Для готового дубля
исходную опору подтверждают по материалам генерации или импорта. Studio
копирует номер версии, путь и SHA в запись дубля. В раскадровке версии
сценария и фактическая опора подписаны отдельно. [Инструкция](SegmentPreview.md#studio-reference-versions).

На изолированной копии главы 14 зарегистрированы две версии «Часов Эйко».
«Разграбленный лагерь» использует **v1** (`4E229863…`), «Тихий привал у
заставы» переведён с **v1** на **v2** (`DAFC4E2C…`). На стыке 887/888
видны **v2** у сцены и **v1** у готового дубля CH14-001A. Фактическую опору
v1 подтверждает настройка `first_frame` в [материалах CH14-001A](../TrueMoon.Tales.Videos/ChapterAdaptations/TrueMoonTales/Chapter14/Shots/CH14-001A.md).

Выполнены шесть записей через UI и Enerit. После остановки backend повторно
открыли проект через ProjectStore и сверили ревизию 67 и 66 записей истории,
включая все 60 прежних. Сверены
содержимое источника после записи фактической опоры, поля монтажа, SHA
декодированного кадра 191 и 32 входа, включая PNG, MP4 и исходную копию.
Новый тест через raster проверяет также конфликт ревизии, запрет изменения
опоры дубля и отказ при подмене PNG на прежнем пути. Отдельный тест проверяет
наследование и снятие назначения действия.

В Release прошли **789 тестов**, 5 пропущены по условиям окружения.
Отдельно прошла приёмка главы 14 через UiSession и CPU raster на Release EXE.
Снимки, TRX и итоговая копия лежат в
`src/.local/ui07-reference-versions-20261119/chapter14-run02/`.

<a id="studio-plan-joins"></a>
## UI-07 — сравнение соседних планов внутри сцены, 19.11.2026

Studio **1.2611.19.10-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol18.
В режиме «Стыки планов» слева виден последний кадр предыдущего плана,
справа — первый кадр следующего в том же монтажном окне. Видны длина
паузы, исходный кадр видео или начало SHA опоры. Рядом с каждым кадром
можно открыть замечание. При изменении проекта Studio убирает старые кадры.
После «Обновить» выбранная пара открывается на новых позициях, если планы
по-прежнему соседствуют. [Как открыть сравнение](SegmentPreview.md#studio-plan-joins).

На изолированной копии главы 14 проверен стык 887/888 в сцене «Тихий
привал у заставы». Слева — исходный кадр 191 дубля «Духи у ладони Лайтера»,
справа — опора «Ход часов» `CH14-001B.FirstFrame.H3.v1.png` (SHA `DAFC4E2C…`).
Между кадрами нет паузы. На снимке видны та же композиция и расположение
персонажей по обе стороны стыка. Также проверены две склейки одного действия
на 803/804 и открытие с отменой замечаний к 887 и 888. Сверены SHA проекта,
ревизия 61, все 60 записей истории и 32 входа, включая прежний MP4 аниматика.

В Release прошли 787 тестов, 5 пропущены по условиям окружения.
Новые проверки охватывают порядок планов, паузы, неоднозначные наложения,
отрисовку двух разных кадров через Enerit, защиту от устаревшей ревизии
и повторное чтение после переноса. Глава 14 проверена отдельно через
UiSession и CPU raster при 1280×900 и 840×660 с масштабом 150% для компактного
вида. Снимки, отчёт и TRX лежат в `src/.local/ui07-plan-joins-20261119/`.

<a id="studio-frame-notes"></a>
## UI-07 — замечания к кадру и версии опоры, 19.11.2026

Studio **1.2611.19.9-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol18.
Замечание можно сохранить из плана или со стороны стыка. Для дубля
запоминаются исходный кадр, ID клипа и дубля и SHA декодированных пикселей.
Для опоры — смещение внутри плана и SHA исходного PNG/JPEG. «К кадру
на шкале» повторно сверяет материал и открывает найденную позицию.

Запись проходит через общий writer с ожиданием ревизии и SHA проекта.
Конфликт сохраняет текст в форме до перечитывания снимка. Обрезка нужного
кадра или смена версии опоры оставляет текст и показывает
«Нужна перепроверка». Замена PNG с сохранением прежнего пути проверена
отдельно. Привязка доступна для видео и опор в раскадровке.

На изолированной копии главы 14 закрепили замечания на кадрах 887/888.
После переноса исходный кадр 191 дубля открылся на 891-м кадре шкалы,
прежняя опора — на 892-м. Обрезка убрала кадр 191, а назначение другой опоры
изменило SHA. Оба замечания сохранились и запросили перепроверку. Копия
перешла с ревизии 61 на 67, история с 60 на 66 записей. Сверены исходный
проект, прежняя история и 32 входа.

В полном Release-прогоне прошли 784 теста, 5 пропущены по условиям
окружения. UiSession/raster проверил точный переход на шкалу и сохранение
черновика. Отдельные тесты покрыли дробную обрезку, разные частоты кадров
и прежний видеоответ HTTP/CLI. Снимки и TRX лежат в
`src/.local/ui07-frame-notes-20261119/`.
[Замечания в раскадровке](SegmentPreview.md#studio-frame-notes).

<a id="studio-animatic-bridges"></a>
## UI-07 — связки сцен в аниматике главы 14, 19.11.2026

На новой изолированной копии использовали Studio **1.2611.19.8-alpha**
из коммита `43a6bdc`. Добавили пять текстовых карточек по сохранённой
версии главы. Часть прежних карточек сократили, чтобы уложить связки в
существующие окна и сохранить длительность 48 секунд.

| Добавленный план | Кадры | Строки главы 14 |
|---|---|---|
| Завод часов | `[144, 216)` | 269–275 |
| Закрепление цепочки на поясе Эйко | `[216, 288)` | 287–301 |
| Приказ Бьёрнса уйти с поляны | `[480, 552)` | 417–435 |
| Возвращение к заставе в сумерках | `[552, 600)` | 439–455 |
| Помощь Лайтера с ожогом | `[600, 672)` | 465–485 |

На стыке 287/288 показано закрепление часов перед замером. На стыке
671/672 карточка помощи Лайтера переходит в прежнюю опору с духами огня.
В обоих стыках сверены записи выходного и входного состояния. Кадры
959/960 проверены на сохранение финального звукового мостика. Окна,
клипы `CH14-001A` и обе опоры сохранили свои позиции. Добавленные действия
представлены карточками с временным звуком.

UiSession/raster прошёл 23 перемотки через кадры стыков. FFmpeg независимо
декодировал весь H.264/AAC MP4 и проверил 26 кадров. Итог — **1152 кадра
при 24 кадр/с, 896 × 516, 48 с**. PCM предпросмотра численно совпал с
независимым декодом на 2 304 000 отсчётах каждого канала. Первый пик тика
пришёлся на 6,582 с. Интервал между пиками через склейку на 12-й секунде
составил 0,502 с, через финальную склейку — 0,500 с. С 43-й секунды PCM
равен нулю.

Копия перешла с ревизии 41 на 61, история — с 40 на 60 записей. После
переоткрытия и предпросмотра сверены SHA проекта, прежней истории и 24
входов. SHA нового MP4 —
`76CA4584D093EC8973487991F9FCAE369188828913EC01801CBD8B3079B95BCE`.
MP4, лист стыков, монтажный план, свидетельства и TRX находятся в
`src/.local/ui07-animatic-bridges-20261119/run01/`.

<a id="studio-scene-joins"></a>
## UI-07 — сравнение сцен в раскадровке, 19.11.2026

Studio **1.2611.19.8-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol17.
В режиме «Стыки сцен» рядом видны последний и первый кадры соседних
сохранённых окон, выходное и входное состояния и пояснение к переходу.
Можно сравнивать видео, опоры и текстовые карточки. Длина паузы между
окнами показана отдельно. Совпадение относится к записям автора, а
соответствие кадрам проверяется при просмотре.

Оба состояния и пояснение сохраняются одной командой через writer с
ожидаемой ревизией и SHA. При конфликте кадры очищаются, черновик остаётся
доступен. «Обновить» перечитывает кадры и текущую ревизию перед следующим
явным сохранением. Запись привязана к паре монтажных окон. Команда не
пересобирает монтаж и не правит длительности.

На отдельной копии главы 14 через UiSession/raster и опубликованный локально
EXE проверили карточки часов на кадрах 287 и 288 и карточку замера рядом с
готовой опорой привала на кадрах 671 и 672. Первый случай показывает
расхождение записей, во втором сохранено пояснение к недостающей связке.
После двух записей копия перешла с ревизии 39 на 41, история с 38 на 40
записей. Повторное открытие подтвердило заметки и SHA. Сверены исходники,
опоры, прежний снимок, история и монтажные окна с клипами.

В Release прошли 779 тестов, 5 пропущены по условиям окружения. Целевая
проверка покрывает также отказ при устаревшем SHA, сохранение черновика,
перечитывание, отмену и возврат в монтаж с текущей ревизией. Отдельная
проверка копии главы 14 прошла. TRX, снимки и проект находятся в
`src/.local/ui07-scene-joins-20261119/`. Native/DPI проверка в Windows
остаётся отдельной. [Работа со стыками](SegmentPreview.md#studio-scene-joins).

<a id="studio-continuity-pilot"></a>
## UI-07 — сверка непрерывности четырёх сцен главы 14, 19.11.2026

Описали вход и выход четырёх сцен по той же версии главы. Проверили восемь
кадров шкалы, семь кадров готового дубля и обе опоры. Результаты относятся
к [аниматику UI-06](#studio-episode-pilot) на изолированной schema2-копии,
ревизия 39. SHA снимка, медиа и 38 файлов истории совпали до и после сверки.

| Стык | Что показала сверка |
|---|---|
| Лагерь → замер, 12 с | По главе Эйко заводит найденные часы, а Рэй закрепляет цепочку на её поясе (269–301). Последняя карточка оставляет стрелки замершими, первый план замера пропускает смену состояния. |
| Замер → привал, 28 с | По главе Бьёрнс велит уходить после шума в лесу. У заставы в сумерках Лайтер снимает повреждённую перчатку и частично исцеляет ожог (417–485). Пилот сразу переносит к духам огня и часам в руках Эйко. Причина ухода и помощь Лайтера остаются за кадром. |
| Дубль → опора B, 37 с | На последнем кадре дубля и выдержке сохраняются положение руки и открытая крышка. Царапина и крепление цепочки на просмотренных планах не различимы уверенно. |
| Привал → мысль о Рин, 40 с | Тики переходят на финальную карточку. Измеренные пики 39,5816 и 40,0816 с дают шаг 0,5000 с через стык. С 43-й секунды PCM равен нулю. |

Карта состояний и кадры сохранены локально в
`src/.local/ui07-continuity-20261119/`. В нём `Continuity.md`, `SceneJoins.png`,
`WatchDetails.png`, `Inspection.json` и `WatchBridge.json`. Это ручная
сверка. Сохранение состояний и сравнение в интерфейсе остаются в плане UI-07.

<a id="studio-episode-pilot"></a>
## UI-06 — четырёхсценный пилот «По следу аномалии», глава 14, 19.11.2026

В изолированной schema2-копии собрали эпизод из выбранных фрагментов главы.
Проверка прошла на опубликованном EXE Studio **1.2611.19.7-alpha** из
коммита `8b36cfd`, с TrueMoon **1.2611.17.1-alpha** и Enerit protocol16.
У главы и всех 12 привязок один SHA
`C97C8FA1950F6C6FBC67AF68B96C57037B121D6AD2A10A585E6BDA63CA1001EF`.

| Сцена | Кадры шкалы | Изображение | Звук |
|---|---|---|---|
| Разграбленный лагерь | `[0, 288)` · 0–12 с | Пустой кофр и находка часов, две текстовые карточки | Временный лесной фон |
| След аномалии | `[288, 672)` · 12–28 с | Измерение и направление следа, две текстовые карточки | Тот же фон с непрерывным участком исходника |
| Тихий привал у заставы | `[672, 960)` · 28–40 с | Две опоры и две части `CH14-001A` с исходными кадрами `[0, 108)` и `[108, 192)` | Временный гул пластины, тики часов с 37-й секунды |
| Мысль о Рин | `[960, 1152)` · 40–48 с | Текстовая карточка по строкам 655–657 | Тики продолжаются до 43-й секунды, затем тишина |

Старт привала перенесли с 0 на 672 одним сохранением ProjectStore под
writer lease, с проверкой ревизии и SHA. Остальные сцены, привязки и дорожки
записаны через Enerit. Копия перешла с ревизии 19 на 39, история с 18 на
38 записей. Сверены SHA прежней истории, исходной главы, медиа и прошлой
копии. Переоткрытие, раскадровка и предпросмотр сохранили SHA рабочего
снимка и истории. Временное задание удалено после закрытия backend.

Сквозная проверка UiSession/CPU raster прошла. Из раскадровки пройдены семь
переходов к кадру и переход к заключительному действию. В плеере проверены
девять перемоток, включая обе стороны трёх границ сцен и кадр 1151.
На стыке `803 → 804` подтверждены кадры дубля 107 и 108. На стыке
`887 → 888` между последним кадром дубля и выдержкой на опоре получено
41,82 дБ RGB PSNR. FFmpeg декодировал весь файл, на контактном листе
проверены 18 кадров, включая кириллические карточки и обе стороны стыков.

Аниматик — **48 с, 1152 кадра при 24 кадр/с, 896 × 516, H.264/AAC
48 кГц стерео**. SHA MP4 — `45C3C45B6590F9D8AF1505375FF5E735340D4DD8E5C2582EC85AECD83A645B74`.
PCM из Enerit совпал по численным значениям с независимым декодом MP4 на
всех 2 304 000 отсчётах каждого канала. Повторная сверка в UI-07 выявила
различие в знаке нуля у 30 значений. На восьми стыках корреляция с миксом
исходных дорожек составила 0,9998–1,0000. С 43-й секунды PCM равен нулю.
Звук проверен по PCM, воспроизведение через динамики остаётся отдельной
проверкой. Использованы пять текстовых карточек и временные звуки без
реплик и музыки. Это пилот выбранных сцен. Авторский эпизод на 3–5 минут
и его архив входят в оставшиеся этапы [плана](Plan.md#studio-adaptation-timeline).

Локальный комплект — `src/.local/ui06-episode-20261119/run01/`.
В нём `Chapter14-Episode-Animatic.mp4`, `Joins.png`, `EditDecision.json`,
`Episode.trx`, `Acceptance.json`, проект и raster-снимки.

<a id="studio-screenplay"></a>
## UI-06 — экран сценария с фрагментом главы, 19.11.2026

Studio **1.2611.19.7-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol16.
Во вкладке «Текст главы» рядом с порядком планов видны назначение сцены,
«Что видим», «Что слышим» и сохранённый фрагмент с номерами строк и SHA.
При выборе действия используется его версия текста или привязка сегмента.
Фрагмент остаётся доступен в формах редактирования и перестановки.

«Переставить» открывает черновик порядка для выбранного действия. При
сохранении writer сверяет ревизию и SHA. Сценарная последовательность
задаёт раскладку временных планов, а сохранённые клипы занимают свои кадры.
Если ранее размещённая заглушка перестаёт помещаться в окно, Studio
сохраняет черновик формы и сообщает о конфликте раскладки.

На побайтной копии «Тихого привала» из главы 14 пройдены переходы «К действию»
и «К кадру» для плана «Ход часов». Из интерфейса сохранены назначение сцены
и заметки действия. Копия перешла с ревизии 17 на 19, история с 16 на 18 записей.
Попытка поставить план часов перед дублем отклонена, контрольные суммы снимка,
истории и исходников сверены. Повторный CPU-аниматик длиной 288 кадров
побайтно совпал с MP4 первого пилота, включая звук.

В Release прошли 770 тестов, 5 пропущены по условиям окружения. Отдельный
прогон копии главы 14 прошёл с EXE из локальной поставки через UiSession/raster.
Снимки, TRX, копия проекта и новый MP4 находятся в
`src/.local/screenplay-workspace-20261119/chapter14-run02/`.
[Работа с экраном сценария](Scenario.md#studio-screenplay).

<a id="studio-chapter14-pilot"></a>
## UI-06 — пилот «Тихий привал у заставы», глава 14, 19.11.2026

Сцену собрали в изолированной schema2-копии, созданной из пустого снимка
Studio. Входы скопированы побайтно из Texts и Videos. Сегмент привязан к
строкам 489–507, действия — к строкам 439–449, 489–507 и 637–655 той же главы.
SHA главы — `C97C8FA1950F6C6FBC67AF68B96C57037B121D6AD2A10A585E6BDA63CA1001EF`.
Тест использовал Studio **1.2611.19.6-alpha** из коммита `2f70f6d`.

| Кадры шкалы | Материал | Звук |
|---|---|---|
| `[0, 24)` | Начальная опора `CH14-001A` | Входит временный гул нагревательной пластины |
| `[24, 132)` | `CH14-001A`, исходные кадры `[0, 108)` | Гул продолжается |
| `[132, 216)` | Тот же дубль, исходные кадры `[108, 192)` | Гул продолжается |
| `[216, 288)` | Переходная опора `CH14-001B` из последнего кадра дубля | Входят временные тики часов |

Через UiSession/raster и Enerit пройдены четыре перехода «К кадру» и два
«К действию». На второй склейке сверены кадр 132 шкалы и кадр 108 исходника.
В предпросмотре проверены семь перемоток, включая обе стороны каждого из трёх
стыков. FFmpeg декодировал весь файл. Сверены 14 кадров с исходниками и
контактный лист стыков. Между последним кадром дубля и началом выдержки на
опоре получено 41,86 дБ RGB PSNR. В стыке частей дубля идут исходные кадры
107 и 108. PCM предпросмотра побайтно совпал с независимым декодом MP4 по
576 000 отсчётов на канал и подтвердил непрерывность гула и вход часов на 9-й
секунде. Первая атака тика расположена через 80 мс после входа дорожки.

Аниматик — **12 с, 288 кадров при 24 кадр/с, 896 × 516, H.264/AAC 48 кГц
стерео**. SHA MP4 — `8ADB200EB82FE7984DF35EAF746079F1BBF5BF223F549EFDCD39C8E6A5D73405`.
В одном прогоне открытие заняло 0,67 с, подготовка аниматика 3,25 с,
готовность первого кадра и звука после открытия плеера 0,56 с. Семь перемоток
заняли 0,59–0,66 с. Ревизия 17 и 16 записей истории сохранились после просмотра.
Проверены SHA главы, трёх медиафайлов и их копий. Writer освобождён, временное
задание удалено. Проверка выполнена на CPU, звук проверен по сигналу.

`Chapter14-Animatic.mp4`, проект, `EditDecision.json`, `Joins.png`, снимки,
TRX и отчёты находятся в `src/.local/ui06-chapter14-20261119/run04/`.
`CH14-001B` представлен подготовленной опорой продолжения.
Приёмка полной сцены с диалогом и целого эпизода остаётся отдельной задачей.
[Критерии UI-06](Plan.md#studio-adaptation-timeline).

<a id="studio-storyboard"></a>
## UI-06 — обзор раскадровки и переходы, 19.11.2026

Studio **1.2611.19.6-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol15.
«Раскадровка» показывает монтажные склейки и сценарные планы по сегментам.
В карточке выбранной строки видны тайминг, описание и версия привязанного
текста. Studio загружает для выбранной строки первый монтажный кадр видео
или назначенный PNG/JPEG. Временные планы используют раскладку аниматика.

«К действию» выделяет действие и связанную склейку. «К кадру» открывает точный
кадр клипа или отмечает временный план в его окне. Действие без рассчитанного
кадра остаётся доступным из списка сценария. Переход сверяет сохранённую
ревизию и SHA. Если снимок изменился, список обновляется для нового выбора.

Сквозной прогон UiSession/raster → Enerit проверил две склейки одного действия,
выбор второй склейки и фокус действия, переход на кадр 88 шкалы и кадр 11
источника, чтение PNG, переход на временный план на кадре 100 и действие без
позиции. При внешней правке устаревший переход остановился. Открытие и переходы
сохранили исходные байты проекта и историю. Снимки сделаны при scale 1 и 1.5.

В Release прошли 769 тестов, 5 пропущены по условиям окружения. Четыре
сквозных сценария UI-06 повторены с EXE из локальной поставки. TRX и снимки
находятся в `src/.local/storyboard-20261119/`. Проверки UI выполнены через
CPU raster на изолированных проектах.

[Работа с раскадровкой](SegmentPreview.md#studio-storyboard) · [Критерии](Plan.md#studio-adaptation-timeline).

<a id="studio-ui06"></a>
## UI-06 — версия текста и аниматик всей шкалы, 19.11.2026

Studio **1.2611.19.5-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol14.
У сегмента и действия можно сохранить фрагмент главы из `@texts` с SHA-256
исходного файла и включительным диапазоном строк. Сохранение использует
одного writer и ожидаемые ревизию и SHA проекта. Если глава изменилась
после чтения, Studio сохраняет черновик формы и просит перечитать текст.
После сохранения Studio показывает выбранный фрагмент из снимка проекта.

«Аниматик» собирает временный CPU-предпросмотр всей сохранённой шкалы.
Готовые клипы идут по монтажным интервалам. Для действий без дублей можно
назначить PNG/JPEG. Остальные планы показываются текстовыми карточками,
паузы идут чёрным. Временный звук монтируется через существующие дорожки.
При отсутствии длительности или пересечении временного плана с клипом
подготовка сообщает о проблеме с раскладкой.

Сквозные проверки UiSession/raster → Enerit прошли на изолированных проектах.
Проверены запись в историю и отказ с изменённым SHA главы, сохранённый
фрагмент после изменения файла, просмотр 24 кадров без готовых дублей и
отказ при отсутствии длительности или неверном SHA проекта. В смешанном
аниматике проверены 144 кадра при 24 кадр/с, видео, стоп-кадр, кириллица,
чёрные паузы, PCM временной дорожки, перемотка и очистка временного задания.

В Release прошли 768 тестов, 5 пропущены по условиям окружения. Все 332
Python-теста прошли. Три сквозных сценария UI-06 повторены с EXE из локальной
поставки. TRX и снимки находятся в `src/.local/ui06-20261119/`. Проверки UI
выполнены через CPU raster. Нативное окно и аудиоустройство не проверялись.

Обзор раскадровки и приёмка полного авторского эпизода остаются в плане.
[Порядок работы](SegmentPreview.md#studio-timeline-animatic) · [Критерии](Plan.md#studio-adaptation-timeline).

<a id="studio-timeline-readiness"></a>
## UI-05 — список проблем у таймлайна, 19.11.2026

Studio **1.2611.19.4-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol13.
Кнопка «Проблемы» открывает прокручиваемую панель рядом со шкалой.
Список показывает общее число найденных проблем и до 24 строк в порядке
кадров. «К клипу» выделяет монтажный элемент, «К ассету» открывает
дубль или звуковую дорожку.

Проверка использует правила CPU-планировщика и читает сохранённый
монтаж. Отчёт сверяется по ревизии и SHA до и после проверки. Список
обновляется при сохранении и возврате из сценария или дорожек.
«Обновить» перечитывает проект и доступность его файлов.

В сквозном прогоне UiSession/raster были две независимые ошибки
одновременно. Из списка открыт клип без дубля и перепривязан
видеофайл в библиотеке. По возврату к монтажу осталась одна проблема.
После назначения дубля и обновления список очистился. Проверены
порядок строк, отчёт из 30 проблем, отказ с неверным SHA, история
правок и отсутствие заданий экспорта от самой проверки.

В Release прошли 765 тестов, 5 пропущены по условиям окружения.
Шесть сквозных проверок повторены с EXE из локальной поставки.
TRX и растровые снимки находятся в `src/.local/readiness-list-20261119/`.

<a id="studio-readiness-diagnostics"></a>
## UI-05 — переход из ошибки готовности, 19.11.2026

Studio **1.2611.19.3-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol12.
Проверка перед MP4 и подготовка рабочего просмотра показывают первую
блокирующую проблему сохранённого монтажа. Общий CPU-планировщик передаёт
причину и идентификаторы цели по ревизии и SHA проекта.

- «К клипу» открывает шкалу на нужном клипе, включая клип без
  назначенного дубля. «К ассету» открывает нужный дубль в библиотеке или
  точную звуковую дорожку.
- Для пересечения отключённого `legacy_root` с корнем чтения показана
  причина в конфигурации. Кнопки перехода появляются у ошибки элемента.
- Переход сверяется с сохранённым снимком. Если он сменился, Studio
  просит повторить проверку. Проверка и навигация не создают запись
  проекта или задание экспорта.

Через UiSession/raster и реальный backend проверены клип без дубля,
отсутствующий видеофайл и переход к его дублю, повторная проверка после
возврата файла, переход к музыке и устаревшая ссылка, а также пересечение
корней. Сверены SHA проекта, история и отсутствие заданий.
[Список проблем у таймлайна](#studio-timeline-readiness).

В Release прошли 763 теста, 5 пропущены по условиям окружения.
Пять сквозных проверок повторены с локальной поставкой EXE.
TRX и растровые снимки в `src/.local/readiness-20261119/`.

<a id="studio-preview-range"></a>
## UI-05 — рабочий просмотр диапазона, 19.11.2026

Studio **1.2611.19.2-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol11.
В «Рабочем просмотре» выбираются кадры начала и конца. «По сегменту»
подставляет границы текущего окна. CPU рендерит диапазон `[начало, конец)`
по сохранённым ревизии и SHA. «Подготовить проект» запускает полный просмотр.

Рендер учитывает только пересекающиеся с диапазоном медиа. Скорость клипа,
фазы титров и переходов вычисляются по кадрам проекта. Звук обрезается
по отсчётам после обработки источника. Просмотр временный и поддерживает
отмену. В плеере заголовок показывает границы в кадрах проекта, поле
перемотки принимает номер кадра внутри подготовленного участка с нуля.

На той же изолированной копии Клэр (ревизия 81, 6 046 кадров) сняты
замеры через UiSession/raster и локально собранный релизный EXE.
Диапазон `[5784, 6046)` содержит 262 кадра, два клипа, кириллический
титр и участок песни. Каждый режим измерен один раз.

| Замер | Диапазон | Весь проект |
|---|---:|---:|
| Подготовка CPU MP4 | 3,52 с | 71,28 с |
| Первый кадр с учётом подготовки | 3,71 с | 71,55 с |
| Готовность кадра и звука с учётом подготовки | 5,52 с | 88,83 с |

Независимо сверены 12 кадров и по 524 000 отсчётов звука на канал
с тем же интервалом полного MP4. После отдельного кодирования максимальная
средняя ошибка RGB на проверенных кадрах — 1,34 из 255, корреляция
декодированного AAC — 0,994. Полный MP4 совпал по SHA с полным просмотром 4Б.

Сквозные проверки покрыли валидацию границ, конфликт ревизии, кадры
при изменённой скорости, переход, титр и звук, отмену и освобождение
временной работы при завершении сессии. Проект и его история сохранили SHA.
В Release прошли 759 тестов, 5 пропущены по условиям окружения.
В Python прошли 332 теста.
Артефакты прогона в `src/.local/preview-range-20261119/bench/`.
[Переходы из ошибок готовности](#studio-readiness-diagnostics).

| Контракт | Проверка |
|---|---|
| Диапазон, конфликт ревизии, кадры и звук | `RangeReview_FromRaster_PreservesProjectCoordinatesAndMatchesFullExport` |
| Отмена и сохранность проекта | `RangeReview_CancelThroughRaster_LeavesProjectAndDurableExportsUntouched` |
| Только пересекающиеся медиа в снимке | `RangePlan_PinsOnlyIntersectingInputsWithoutChangingTheirProjectTime` |

<a id="studio-opening-pilot"></a>
## UI-05, этап 4В — первые 12 секунд опенинга, 19.11.2026

Изолированная копия опенинга открылась через опубликованный backend EXE
**1.2611.19.1-alpha**. Команда `--migrate-project` перевела копию из
schema1 / рев. 1 в schema2 / рев. 2. Сверены ID и связи 37 источников
и 34 дублей, сохранены `legacy_document` и точные байты schema1 в истории.
SHA авторского JSON, пяти видео и MP3 совпали до и после прогона.

По [монтажной карте опенинга](../TrueMoon.Tales.Videos/Opening/Plan.md#монтажная-карта)
через Enerit собраны `OP-001A–D` по 48 кадров и первые 96 кадров
`OP-002`. На шкале длиной 288 кадров четыре жёсткие склейки.
В пилоте с кадра 0 играет песня `QUIERA VOLVER` с коэффициентом громкости 0,8,
исходный звук дублей отключён. Через окно сохранён маркер
«Общий план» на кадре 192. После перезапуска совпали ревизия 20 и SHA
`1E3F954D15A60F6BAFE1F69B14CE36693E88F4320583590C37D0E5435E61D276`.
Просмотр и экспорт сохранили ревизию и 19 снимков истории.

| Проверка в UiSession/raster | Результат одного прогона |
|---|---|
| Повторное открытие с отдельным backend до первого кадра | 0,39 с |
| Рабочий просмотр до готовности MP4 и до готовности кадра и звука | 4,14 с и 5,31 с |
| Переход к кадру | 0,77–1,17 с, десять переходов, включая обе стороны всех склеек |
| Черновой экспорт до готовности и до сохранённого файла | 4,22 с и 4,49 с |
| Сохранённый MP4 | 12,000 с, 288 кадров, 24 fps, H.264 yuv420p 896 × 516 и AAC 48 кГц стерео |

Совпали SHA рабочего просмотра и MP4, 15 кадров и полный PCM
по 576 000 отсчётов на канал. FFmpeg независимо декодировал оба потока
MP4, сравнил 15 кадров с исходными дублями и три участка AAC с исходной
песней. SHA256 файла — `7449329C782906F75F2F9A0CAD66198EDCD398F312F71328A389F259E31338DC`.

Для повторения используются отдельные `projects_root` и `exports_root`,
write grant только на копию и alias старого пути к скопированным медиа.
Сквозная проверка Release прошла. Writer освобождён, временный просмотр
удалён, проверочные процессы завершены. Тестовая копия, MP4, монтажные
интервалы, кадры и отчёты находятся в `src/.local/opening-4v-20261119/run02/`.
Прогон охватывает локальные H.264/AAC MP4 и MP3. Музыкальные акценты,
полная версия опенинга, физический ввод и звук на устройстве остаются
за рамками пилота. [Дальше — просмотр диапазона](Plan.md#studio-preview-range).

<a id="studio-clair-long-scale"></a>
## UI-05, этап 4Б — длинная шкала и восстановление, 19.11.2026

На изолированной schema2-копии Клэр проверены **6 046 кадров (4:11,917
при 24 fps), 25 окон и 74 клипа**. Первые 20 секунд сохранены из 4А.
Для замеров шкала продолжена повторными размещениями тех же пяти готовых
дублей и полной песней с кадра 192. Повторные размещения и титр добавлены
для технической проверки. Замеры выполнены через production View,
UiSession/raster и Mithril/Enerit с опубликованным EXE
**1.2611.19.1-alpha**. В трёх открытиях совпали ревизия 81 и SHA JSON.

| Проверка | Измерение |
|---|---|
| От запуска с отдельным backend до кадра выбранного клипа | 448–495 мс, медиана 479 мс, три запуска |
| Первый кадр полного рабочего просмотра | 77,36 с, из них 77,14 с на подготовку MP4 и 0,23 с от открытия плеера до кадра |
| Готовность звука полного просмотра | 96,23 с суммарно, 19,09 с от открытия плеера до доступного «Старт» |
| Переход к кадру в готовом просмотре | 607–656 мс, медиана 632 мс, девять переходов, включая последний кадр 6045 и возврат к началу |

Полный черновой MP4 независимо декодирован FFmpeg. Подтверждены 6 046
кадров, H.264 896 × 516 и AAC 48 кГц стерео. Проверены границы чёрных
переходов, кириллический титр у конца шкалы, тишина в паузе пролога и
звуковые отсчёты после входа песни, в середине и у конца. На отдельной
копии Enerit отклонил сдвиг клипа с якорем 5952 и защищённой паузой.
Ревизия, SHA и история при отказе совпали.

- **Запись.** На двух длинных копиях внесён сбой до и после атомарной
  замены JSON. Обычное открытие запросило восстановление. Опубликованный
  EXE через `--recover-project` довёл запись с ревизии 81 до 82,
  сохранил один снимок прежнего JSON и очистил журнал. Повторный запуск
  сохранил точные байты проекта и истории.
- **Экспорт.** Аварийно остановлен только backend активного задания
  на 6 046 кадров. Worker освободил блокировку. После перезапуска
  восстановлено состояние `interrupted`, сохранены ID и SHA запроса.
  Повторная отправка с тем же ключом вернула это же задание без
  повторного рендера и готового MP4. На второй длинной копии черновой
  экспорт завершился за 73,68 с. После перезапуска он сохранил
  `completed` и SHA файла. Выдача блока по Enerit совпала с байтами
  файла, а SHA всего MP4 совпал с рабочим просмотром
  `5AE0590F4920314B2DCD64C1A7F8A058F341AE90C556F7147FCA348772EA029D`.

В Release прошли пять проверок основного прогона и два дополнительных
сценария восстановления длинного экспорта. SHA исходного JSON,
54 исходных снимков истории, шести медиа и JSON копии 4А подтверждены
после прогона. Все 79 снимков истории 4А сверены в семи копиях.
Временный просмотр удалён при закрытии backend, проверочные процессы
завершены.
Локальные копии, TRX, замеры, растровые снимки и MP4 находятся
в `src/.local/clair-4b-20261119/run02/` и `run03/`. Звук на устройстве
и физический ввод за рамками этого прогона.

По замерам в план добавлен рабочий просмотр выделенного диапазона.
[Критерии и очередь](Plan.md#studio-preview-range). [Результаты 4В](#studio-opening-pilot).

<a id="studio-clair-pilot"></a>
## UI-05, этап 4А — короткий фрагмент Клэр, 19.11.2026

Пилот прошёл с опубликованным EXE Studio **1.2611.19.1-alpha**, через
Mithril/Enerit и production View в UiSession/raster. Исходный JSON Клэр
schema1 / рев. 55 скопирован побайтно. `--migrate-project` поднял копию до
schema2 / рев. 56. Подтверждены ID проекта и выбранных источников,
сохранение `legacy_document`, 54 скопированных записей истории и точный
снимок schema1 после миграции. SHA исходного JSON и шести медиафайлов
совпали до и после пилота.

Через writer размещены шесть клипов из пяти готовых дублей. Пролог начинается
с `CL-000A`, на 8-й секунде входят `CL-F00A/B` и сохранённая песня.
`CL-F00B` продолжается через границу существующих окон с соседних кадров
источника. На 16-й секунде начинается фрагмент F02 из `CL-F01B/C`.
На копии музыка ограничена 12 секундами. Через окно добавлен маркер
входа песни. После повторного открытия осталась ревизия 80 с SHA
`8F5A7E9DA1D79F4962E726136F1C6A7E7FCAE7CAE06C36E582ACBC6D7452CADF`.
Экспорт и просмотр сохранили эту ревизию и 79 файлов истории.

| Проверка | Результат одного прогона |
|---|---|
| Открытие после перезапуска backend | 0,46 с |
| Рабочий просмотр проекта | CPU подготовка 6,05 с, готовность кадра и звука 8,62 с, семь переходов к кадру 0,67–0,93 с |
| Экспорт через окно, профиль draft | 5,83 с до готовности, 6,09 с до сохранённого MP4 |
| MP4 | 20,000 с, 480 кадров, 24 fps, 896 × 516, H.264 yuv420p и AAC 48 кГц стерео |
| Сверка | Совпали SHA двух MP4, 17 кадров и полный PCM по 960 000 отсчётов на канал. Независимый FFmpeg декодировал весь MP4 и подтвердил 10 соответствий кадров исходникам и четыре чёрных отсчёта. |

SHA256 MP4 — `BD517CE167DFA7497818AF696D954C43D7E0AA25F47DE88FC8A25118F75DF3C3`.
Копия проекта, MP4, контактный лист, TRX, probes и журнал проверок находятся
в `src/.local/clair-4a-20261119/run02/`. Writer освобождён, временный
предпросмотр удалён при закрытии backend.

Пилот использует исходный звук `CL-000A` только в пределах его 124 кадров.
Пауза после клипа осталась без звука. Авторский вариант с репликами и
продолженным дождём требует отдельной приёмки. Роль `Test1`, нативный ввод
и воспроизведение через звуковое устройство в этом прогоне не проверялись.
В первом прогоне `invalid_media` вызвало пересечение отключённого legacy
с каталогом Studio. Разведение корней в конфигурации копии позволило
завершить проверку обычной поставкой. [Результаты 4Б](#studio-clair-long-scale).

<a id="studio-montage-tracks"></a>
## Этап 3Б — дорожки и рабочий предпросмотр, 19.11.2026

Studio **1.2611.19.1-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol10.
Версия зафиксирована по UTC после сверки `origin/main` на `6feeb21`.
Этап опубликован в `origin/main` коммитом `9daa76f`.

- На общей шкале видны музыка, звук сегмента и клипа, титры и маркеры.
  Редактор сохраняет интервалы, громкость, приглушение и оформление через
  writer с ревизией и SHA. Устаревший черновик можно сверить после перечитывания.
- Split переносит звуковые события вместе с правой частью и делит события,
  пересекающие разрез, с сохранением исходника, громкости и тайминга. Удаление
  клипа убирает его звуковые размещения. Undo/redo восстанавливает их снимком.
- CPU-проекция принимает многострочные кириллические титры с фиксированными
  шрифтами. Файл выбранного шрифта входит в проверяемые SHA входов. Глифы
  накладываются завершённым CPU-рендерером после переходов.
- «Рабочий просмотр» готовит временный черновой рендер сохранённой ревизии.
  Доступны статус, отмена, просмотр проекта и сегмента, звук и seek.
  Временный MP4 очищается при штатном закрытии backend.

| Проверка | Свидетельство |
|---|---|
| UiSession, Enerit, кириллица, конфликт, переход и parity кадров/PCM | `Tracks_FromRaster_SaveCyrillicTitleAndMusic_AndReviewBeforeExport` |
| Проверка медиа, split, точная история и undo/redo | `TrackSplit_ThroughWriter_PreservesSoundAndUndoRestoresItsExactPlacement` |
| Отмена временной подготовки и очистка | `WorkingReview_CancelsAndCleansItsPrivateJobWithoutChangingProject` |

Debug и Release собраны с проверкой `CS1591`. В обоих прогонах прошли
756 тестов, по 5 условных сценариев пропущены. С опубликованным Release EXE
прошли 116 проверок, в Python — 332. SHA входов, TRX, binlogs и растровые
снимки сохранены в `src/.local/montage-tracks-20261119-delivery/`.

Первый просмотр требует подготовить CPU-рендер всего сохранённого монтажа
в профиле draft. Задержку на длинной шкале, нативные ввод/DPI и вывод на
звуковое устройство проверить при приёмке. [Интерфейс](src/WindowDesign.md#montage-tracks) ·
[Контракт](API.md#montage-tracks) · [Ближайшая очередь](Plan.md#ближайшая-очередь).

<a id="studio-montage-review"></a>
## Этап 3А — монтаж клипов и просмотр CPU MP4, 18.11.2026

Studio **1.2611.18.6-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol9.
Версия поставки зафиксирована по UTC после сверки `origin/main` на `8aeabd9`.

- Инспектор поддерживает разрез по курсору, удаление с подтверждением,
  числовой перенос, undo/redo и чёрный переход. Таймлайн отображает
  маркеры, масштабируется и прокручивается. Shift включает привязку.
  Split сохраняет действие, источник и дубль. Правки, разрывающие
  привязанный к клипу звук, отклоняются до записи.
- Монтажная команда проходит через одного writer с ревизией и SHA.
  Undo/redo публикуют новую ревизию из снимка этой сессии, сохраняя точные
  предыдущие байты в истории. Устаревшая команда отклоняется.
- Готовый экспорт текущей ревизии можно открыть на всём проекте или на
  выбранном сегменте. Поддержаны воспроизведение со звуком, шаг и seek.
  Backend сверяет SHA MP4, а просмотр использует его видео и PCM из AAC.
- Сквозной сценарий использует production View, UiSession, CPU raster,
  отдельный процесс Mithril/Enerit и FFmpeg на временном проекте. Проверены
  Escape, stale revision, SHA, история, края затемнения и чёрной паузы,
  смещение сегмента, PCM и отказ при изменённых байтах MP4.
- Debug и Release собраны со строгой проверкой `CS1591`. В каждом прогоне
  прошли 753 теста, 5 условных сценариев пропущены. С опубликованным EXE
  прошли 114 проверок, в Python-регрессии — 332. Локальные логи, TRX,
  SHA входов и raster-снимки сохранены в `src/.local/montage-20261118-delivery/`.

В этапе 3Б остаются редактирование дорожек музыки, звука и кириллических
титров, перенос клипового звука при разрезе и рабочий предпросмотр без
завершённого экспорта. Физические ввод, DPI и звук относятся к отдельной
нативной приёмке. [План 3Б](Plan.md#studio-montage-tracks) ·
[Интерфейс](src/WindowDesign.md#montage-review) · [Enerit](API.md#montage-edits).

<a id="studio-scenario-library"></a>
## Этап 2В — сценарий и материалы, 18.11.2026

Studio **1.2611.18.5-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol8.
Версия выбрана по UTC после сверки `origin/main` на `aa56bab`.

- Экран «Сценарий и материалы» показывает сегменты и действия, связи
  с источниками и монтажные клипы. Текстовое действие сохраняется без
  материала. Плановая длительность хранится отдельно от монтажных кадров.
- Библиотека регистрирует разрешённые ссылки на видео, ищет источники и
  дубли, перепривязывает и сравнивает два выбранных кадра. Привязка источника
  к действию и назначение дубля клипу выполняются отдельными командами.
- Ручное размещение проверяет фиксированное окно, пересечения и длину
  исходника. Окно с новой раскладкой сохраняет положение каждого клипа.
  Прежние окна 1:1 используют прежнюю проекцию до перехода окна на явную.
- Команды отправляются через одного writer с ревизией и SHA. Сквозной
  raster/IPC-прогон подтвердил точные байты истории, сохранение черновика
  при конфликте и отказ при выходе за допустимый путь. Рендер A–B–A через
  CPU backend проверен по SHA, 48 кадрам и цветам на склейках.
  [Сквозная проверка](src/TrueMoon.Tales.Studio.Tests/Raster/BackendScenarioRasterTests.cs).

Debug и Release — по 750 пройдено, по 5 пропущено. Сборка из `dotnet publish`
прошла 111 проверок, Python — 332. Сборки с обязательным CS1591 прошли,
остались предупреждения CS8669 генератора Enerit. Сверены версия EXE
и SHA 261 входного файла. Логи, TRX, binlog и PNG находятся в
`src/.local/scenario-library-20261118-delivery`.

Сценарий проверен на изолированном проекте с CFR-видео и тестовым UI host.
Следующий этап — монтаж и предпросмотр сегмента и проекта.
[Дальнейшие критерии](Plan.md#studio-editor-roadmap).

<a id="studio-project-create"></a>
## Этап 2Б — создание проекта и пустой редактор, 18.11.2026

Studio **1.2611.18.4-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol7.
Версия выбрана по UTC после сверки `origin/main` на `aa56bab`.

- «Создать проект» запрашивает название, размер вывода и FPS. ProjectStore
  публикует пустой документ schema2 с ревизией 1 атомарным переносом каталога
  внутри разрешённого `projects_root`. Список обнаруживает его по каталогу.
  Python-реестр остаётся самостоятельным входом для прежних проектов.
- Новый или существующий проект без назначенного видеодубля открывается
  в обычном монтажном окне с пустым таймлайном. Backend владеет writer,
  команды клипа и MP4 недоступны.
- Миграция и восстановление требуют подтверждения выбранного пути.
  Миграция сверяет ревизию и SHA, recovery дополнительно сверяет точные
  байты журнала под lease. Используются прежние команды Enerit.
- Сквозной raster/IPC-сценарий проверяет создание и открытие из недавних,
  неизменность ревизии и SHA, освобождение writer, отсутствие изменений
  Python-реестра, отказ при занятом каталоге и изменившемся или неверном
  журнале, отмену и однократную миграцию с сохранением исходного JSON.
  [Проверки](src/TrueMoon.Tales.Studio.Tests/Backend/ProjectPickerTests.cs).

Debug и Release — по 747 пройдено и 5 пропущено. Пакет из `dotnet publish`
прошёл 108 проверок, Python — 332. Сборки с обязательным CS1591 прошли,
остались известные CS8669 генератора Enerit. Проверены версия EXE, отказ CLI
при неполных аргументах и 254 SHA входных файлов. Логи, TRX, binlog и PNG
находятся в `src/.local/project-create-20261118-delivery`.

Приёмка использует изолированные проекты и растровый host. Следующий этап
2В открывает сценарные действия и работу с материалами.
[Порядок и критерии](Plan.md#studio-editor-roadmap).

<a id="studio-project-picker"></a>
## Этап 2А — стартовый экран «Проекты», 18.11.2026

Studio **1.2611.18.3-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol7.
Версия выбрана по UTC после сверки `origin/main` на `aa56bab`.

- `--projects --config <файл>` показывает доступные и недавние проекты.
  Каталог читает `Registry.json` и непосредственные подкаталоги `projects_root`
  через allowlist и aliases. C# ProjectStore читает метаданные без writer,
  записи в историю и автоматического преобразования документа.
- При открытии повторно сверяются путь, ID, SHA и разрешение на запись.
  Один редактор владеет backend и writer. Рабочее окно подтверждает готовность
  перед записью в недавние. «К проектам» ждёт завершения backend. Проверка
  черновика и подтверждение прерывания экспорта действуют при закрытии.
- Отдельно показаны пропавший файл, неоднозначное расположение,
  несовместимая схема, требуемые миграция и recovery, запрет доступа или записи,
  отсутствие клипа, занятый writer и сбой запуска. Ключ прежнего задания
  проверяется при загрузке редактора через общий backend.
- UiSession/CPU raster и настоящий Mithril/Enerit проверили открытие двух
  одноимённых проектов и повторное открытие недавнего: клипы, ревизии,
  собственные статусы задания, освобождение writer и неизменность SHA проекта
  и истории. Проверены пустой список, фокус после обновления, стрелки и Enter,
  плохая запись реестра, устаревшие недавние, ссылки и ошибки открытия.
  [Сценарии тестов](src/TrueMoon.Tales.Studio.Tests/Backend/ProjectPickerTests.cs).

Debug и Release — по 744 пройдено и 5 пропущено. Опубликованный EXE прошёл
105 проверок, Python — 332. Сборки с обязательным CS1591 прошли, остались
предупреждения CS8669 сгенерированного кода Enerit. Версия EXE, коды выхода
CLI и 252 SHA входных файлов сверены. Логи, TRX, binlog и PNG находятся в
`src/.local/project-picker-20261118-delivery`.

Нативное окно, Windows DPI и физический ввод остаются отдельной приёмкой.
2А открывает существующий schema2-проект с видеоклипом. Следующий этап 2Б
добавляет «Создать проект», пустой редактор и явные действия миграции и recovery.
[Порядок и критерии](Plan.md#studio-editor-roadmap).

<a id="studio-editor-workspace"></a>
## UI-UX05 — рабочее окно C# и экспорт MP4, 18.11.2026

Studio **1.2611.18.2-alpha**, TrueMoon **1.2611.17.1-alpha**, Enerit protocol7.
Изменения доставлены в `main` коммитом `aa56bab`. Версия выбрана по UTC
от базы `7f93bb5`.

- Полноширинный таймлайн переключается в компактный режим. Просмотр
  исходника сохраняет курсор монтажа. Инспектор показывает сохранённый
  диапазон и текущий черновик.
- Панель «Экспорт MP4» проверяет сохранённую ревизию и SHA, запускает
  CPU-экспорт, показывает прогресс и отменяет по ревизии задания. После
  перезапуска читает статус по сохранённому ключу. MP4 публикуется в
  `exports_root` под новым именем после сверки SHA.
- Приёмка использует изолированный проект, реальный Enerit в отдельном
  процессе, CPU worker и растровое окно. Авторский пилот и физический
  Windows-ввод имеют собственные критерии.

Финальные Debug и Release — по **739 passed**, по 5 прежних opt-in skipped.
Опубликованный EXE — **100 passed**, Python — **332 passed**. В первом
Release-прогоне один прежний тест получил отказ Windows при завершении
дерева декодера. Повтор на тех же бинарниках дал 0 ошибок.

[Сценарий и приёмка](src/WindowDesign.md#workspace-export) · [Порядок этапов](Plan.md#studio-editor-roadmap).

<a id="backend-export"></a>
## STUDIO-BACKEND7 — CPU MP4 через общий backend, 18.11.2026

Studio **1.2611.18.1-alpha**, TrueMoon **1.2611.17.1-alpha**, SDK11/net11/runtime-async.
Версия выбрана по UTC после сверки `main` на `303ed21`. Enerit protocol6,
HTTPv1, schema2 и ProjectContractv1. [Контракт и evidence](src/Verification/BackendExport.md).

- Общий backend принимает экспорт сохранённого монтажа по revision/SHA и
  ключу клиента. Durable Request фиксирует размещение клипов, профиль и SHA
  входных файлов. Правки проекта после приёма не влияют на задание.
- HTTP/CLI управляют заданием с независимой ревизией статуса. CPU worker
  останавливается по отмене или потере владельца. Явный recovery сверяет
  immutable request и MP4, подтверждает результат либо завершает прерванное
  задание без повторного рендера. Покадровые и звуковые проверки используют
  синтетический монтаж в отдельном каталоге.
- SHA MP4 возвращается в metadata. CLI сверяет SHA скачанного файла до
  публикации. Хранилище заданий и артефактов отделено от проекта и истории.

Первый срез поддерживает монтаж с паузами, trim/speed, звуком клипов,
музыкой и событиями. Проекты с титрами или переходами отклоняются явно.
Диалог C# UI, полная preview/MP4 parity и авторская приёмка остаются в плане.

Проверки экспорта — **27 C# и 9 Python**. Финальные Debug и Release —
**по 737 passed, 0 failed, 5 прежних skipped**. Опубликованный EXE —
**98 passed, 0 failed**. Python — **332 passed**. Промежуточные Release-прогоны выявили сбой
raster playback на seek и loss of focus. Studio останавливает известное
чтение видео через `ClosePlayback` с отдельным дедлайном RPC, чтобы
локальная отмена не прерывала запись кадра в общем Enerit-канале.
[Результаты и журналы](src/Verification/BackendExport.md#результаты-18112026).

<a id="backend-trim"></a>
## STUDIO-BACKEND6 — обрезка через общий backend, 17.11.2026

Studio **1.2611.17.6-alpha**, TrueMoon **1.2611.17.1-alpha**, SDK11/net11/runtime-async.
Новый набор включает изменения BACKEND5 и использует следующий rev6;
main d613e87/17.4 сверён перед выбором версии. [Контракт и evidence](src/Verification/BackendTrim.md).

- Trim проходит через единственный writer того же owned EXE/Mithril/Enerit,
  protocol5; expected_revision/SHA и server-side source metadata обязательны.
  Один commit/history, no-op без записи; schema2/ProjectContractv1/HTTPv1 сохраняются.
- Общий расчёт UI/backend показывает локальный draft и scenario 1:1 reflow.
  Фактическая длина клипа отделена от Action.PlannedDurationFrames; protected gap,
  anchors, окно и неизвестные поля сохраняются. M:N editing/split не вводятся.
- UI: оба края, отмена, conflict draft и явное перечитывание; response проверяется
  против рассчитанного draft. HTTP/CLI trim использует ту же backend-сессию.
- CPU MP4 acceptance относится к отдельной synthetic scene через действующий
  DraftRenderer; это не новый backend-export и не полная авторская media acceptance.

Финальные Debug/Release: **по710 passed,0 failed,5 прежних skipped**;
published EXE: **94 passed,0 failed,0 skipped**; Python: **323 tests,OK**.
Новые87C#cases,10raster/16HTTP;231frozen inputs после проверки не изменились.
Обе strict XML/emit сборки:0errors/9generatedCS8669 прежней категории, без suppressions.
Сравнение selected fixture с действующим CPU DraftRenderer прошло по PTS,
H.264/AAC, кадрам с frame ID, чёрным границам и PCM; пределы и evidence в отчёте.

Следом — backend CPU export с immutable request/job, status/cancel/recovery и SHA
артефакта. Физический ввод, Windows DPI и аппаратный audio/native профиль отдельно.
Предыдущий редкий FocusLost timeout и границы его диагностики сохраняются в BACKEND5.

<a id="backend-playback"></a>
## STUDIO-BACKEND5 — просмотр клипа со звуком, 17.11.2026

Studio **1.2611.17.5-alpha**, TrueMoon **1.2611.17.1-alpha**, SDK11/net11/runtime-async.
Версия зафиксирована до финальной приёмки; актуальный main d613e87/1.2611.17.4-alpha
сверен через GitHub. [Контракт, результаты и evidence](src/Verification/BackendPlayback.md).

- UI использует playback-сессии того же owned backend EXE/Mithril/Enerit,
  protocol4. Storage schema2, ProjectContractv1 и HTTPv1 сохранены.
- Непрерывный CFR480×270BGRA, source-in/out/speed/FPS, очередь3; native/music/events
  потоково смешиваются backend в48kHz stereo f32le с gain/mute и absolute sample grid.
  UI получает bounded packets с SHA; пути и декодеры остаются за trusted resolver.
- Play/pause/resume/seek подключены в production Cobalt SceneView; точный курсор
  проекта не восстанавливается с потерей кадра из округлённого source frame.
  Sample clock стартует после первого кадра; смена клипа/Reload/focus/close останавливают поток.
- Каждый Open/Read проверяет revision/SHA до/после данных. Конфликт требует Reload;
  просмотр не меняет проект, историю и writer. Cleanup ограничен дедлайнами;
  потерянный Open-ответ освобождается по idle lease<=20s, автоматического повтора нет.

- Финальные Debug/Release: **по623 passed,0 failed,5 прежних skipped**;
  published EXE: **68 passed,0 failed,0 skipped**; Python: **312 tests,OK**.
  Новые100C#cases,14сквозных;221frozen inputs после проверок не изменились.
  Strict XML/emit builds0errors/9generatedCS8669 закреплённого Enerit, без подавлений.
- Промежуточный FocusLost cleanup-timeout не повторился в финальных D/R/publish
  с10 последовательными focus cycles каждый. Его отдельная причина не установлена;
  усиление Close/регрессия и диагностическая граница описаны в отчёте.

| Контур | Текущая граница |
|---|---|
| Python/Web schema1 | Прежние монтаж, генерация и MP4; историческая приёмка относится к своим датам |
| C# backend schema2 | Открытие, миграция/recovery, sole writer, перенос, HTTP/CLI, resolver/кадры и просмотр выбранного клипа со звуком |
| Целевая модель | DTO/storage поддерживают действия/источники/клипы; полный M:N редактор и split с сохранением действия ещё открыты |

Следом — backend trim/export с revision/SHA и CPU MP4 parity. Непрерывный монтаж
нескольких клипов, VFR, переходы/титры, legacy Web schema2, physical input/DPI и
аппаратная AV-задержка остаются отдельными проверками. Исторические версии и
числа тестов ниже сохраняются. [План](Plan.md#backend-playback).

<a id="backend-media-frames"></a>
## STUDIO-BACKEND4 — media resolver и кадры, 17.11.2026

Studio **1.2611.17.4-alpha**, TrueMoon **1.2611.17.1-alpha**, SDK11/net11/runtime-async.
Версия зафиксирована до финальной приёмки и выше main dcba204/1.2611.17.3-alpha
по NuGet comparison. [Контракт, команды и evidence](src/Verification/BackendMedia.md).

- Protocol3: metadata/один CFR-кадр по asset ID и observed revision/SHA через
  существующий owned backend. Baseline проверяется до/после decode; read-only
  процесс читает кадр даже при writer другой сессии. JSON/revision/history/IDs
  не меняются, writer не перехватывается; schema2/project-contract1 сохранены.
- Trusted resolver поддерживает mounts, relative/absolute/named aliases до IO
  disabled legacy; protected/allowlist/traversal/reparse/device проверки.
  FFmpeg/ffprobe bounded/owned CPU; выход480×270BGRA +pixel SHA. Raw-memory codec
  копирует/возвращает rental; frame cache на диске не создаётся.
- HTTPv1 media-info/frame и CLI backend-media/backend-frame с token, строгими
  полями/types/длиной/SHA и PNG в новый файл через xb; no proxy/redirect/retry.
  Optional config ffmpeg_executable/ffprobe_executable выбирает tools доверенно.
- UI показывает настоящий кадр и перематывает линейкой/кнопками с source-in/out,
  разными fps и speed. Trim/playback не включены. Missing media сохраняет
  metadata editing, переход на него очищает прежнее изображение.
- Финальные D/R: **по523 passed,0 failed,5 прежних skipped**; Python **312 tests,OK**;
  published EXE **54 passed,0 failed,0 skipped**. Новые153C#cases и17Python tests.
  Strict XML/emit builds0errors/7generatedCS8669 (5прежних+2нового DTO), без NoWarn.
- UI/CLI кадры5/20/64 совпали с независимым full decode; actual preview crop,
  разные реальные asset files, late baseline conflict и stop/cancel/EOF/overflow
  cleanup проверены. 99PNG D/R и48publish совпали; native/font SHA и disposal
  подтверждены. Авторские данные, GPU, TrueMoon-код и native окна не затронуты.

Следом — непрерывное воспроизведение и звук; backend trim/export/полная MP4 parity,
legacy Web UI schema2, physical Escape/keyboard/DPI/long timeline и прежний native
AV остаются открытыми. [План](Plan.md#backend-media-frames).

<a id="framework-requests-acceptance"></a>
## STUDIO-REQUESTS1 — приёмка заявок, 17.11.2026

Studio **1.2611.17.3-alpha**, TrueMoon **1.2611.17.1-alpha**. STUDIO-BACKEND3
закоммичен и отправлен в main как c78ab18 /1.2611.17.2-alpha; текущий набор —
отдельное обновление зависимостей и Source-режима package bootstrap.

Принят ENE6e: generated XML docs исправлены,19CS1591 исчезли. Остаются5CS8669
из существующего nullable backlog; NoWarn не добавлен. Cobalt fixes и SplitView
уже были приняты; их graph/lifecycle/layout/routed checks повторены. Список заявок
актуализирован; подключение панелей отделено от их физической приёмки.

- Полный комплект12packages собран из зафиксированного framework commit22d7f11
  в изолированном каталоге Studio. Native SHA прежний; SHA/nuspec/dependency graph
  и matching generators проверены. Параллельный TrueMoon checkout не изменялся,
  внешняя публикация пакетов не заявлена.
- Non-incremental strict XML/emit builds D/R:0errors/5warnings(CS8669).
  Собственный undocumented public member даёт ожидаемый CS1591 в обоих negative controls.
- Полные D/R: **по370 passed,0 failed,5 прежних skipped**; Python **295 tests,OK**;
  published Release EXE **37 passed,0 failed,0 skipped**. Настоящие UI/CLI/HTTP/
  Enerit/Mithril/writer и конфликты revision/SHA проверены.
- PNG87D/R и36publish совпали;87Release-кадров совпали с BACKEND3 на прежнем
  комплекте. Все raster root/session освобождены. Авторские данные/GPU/native
  окна не использовались; физический ввод/DPI/media/MP4 остаются открытыми.

[Команды/evidence/cleanup и границы](src/Verification/FrameworkRequests.md) ·
[План](Plan.md#framework-requests-acceptance). Следующий функциональный этап —
backend media resolver/aliases и предпросмотр; редактор остаётся move-only.

<a id="backend-http-cli"></a>
## STUDIO-BACKEND3 — HTTP/CLI и одна сессия UI, 17.11.2026

Studio **1.2611.17.2-alpha**, следующий UTC rev после1.2611.17.1-alpha/main f0eae74.
SDK11/net11/runtime-async, TrueMoon1.2611.16.1-alpha и Enerit protocol2 сохранены.
C# EXE теперь требует .NET11 **и ASP.NET Core11 shared runtime** (FrameworkReference,
новых NuGet-пакетов нет). Version зафиксирована до финальных build/test/publish.

--serve-project поднимает versioned HTTP v1 на127.0.0.1, --with-ui добавляет окно
в той же сессии. HTTP и UI используют один BackendConnection и единственный
owned Mithril/Enerit writer. Чтение и Move принимают/возвращают canonical snapshot;
для Move обязательны expected_revision и SHA точных байтов. Автоматических retry,
нового baseline для записи, миграции/recovery и нового writer в адаптере нет.

- studio_agent.py получил backend-project/backend-move, token и required revision/SHA,
  валидацию ответов, отказ от redirects/env proxy и записи без исходного baseline.
  Прежние Python HTTP/CLI schema1 остаются; legacy Web UI ещё не переключён.
- Loopback token нужен для GET/POST, проверяются Host/Origin/размер/форма запроса.
  Пути и права выбираются только trusted launcher/config. Ошибки conflict409,
  invalid_move422, backend unavailable503 и прочие классифицированы.
- 32 новых C# cases +7 Python tests. Полные D/R: **по370 passed,0 failed,5 skipped**;
  Python **295 tests,OK**; published Release EXE **37 passed,0 failed**.
  Non-incremental builds0 errors/24 прежних generated warnings Enerit; подавлений нет.
- Сквозной production UI+raster и отдельный CLI process: один child PID, CLI commit
  во время drag, UI conflict draft, Cancel/Reload, последующий UI commit и CLI read/no-op.
  Scale1/1.5/2; HTTP entrypoint, occupied port, auth/limits и owner exit cleanup прошли.
- PNG просмотрены; listeners/UI/backend/CLI освобождены. Авторские данные,
  TrueMoon-код и GPU/ComfyUI не затронуты; native/physical/DPI/MP4 не объявлены закрытыми.

Далее — backend media resolver/aliases, preview/trim/export. Новый API не превращает
move-only редактор в полный монтажный backend. [План](Plan.md#backend-http-cli) ·
[Контракт, запуск, проверки и evidence](src/Verification/BackendHttp.md).

<a id="backend-move-ipc"></a>
## STUDIO-BACKEND2 — перенос через Enerit и передача writer, 17.11.2026

Studio **1.2611.17.1-alpha** (UTC17.11, rev1); TrueMoon1.2611.16.1-alpha,
SDK11/net11/runtime-async сохранены. Version зафиксирована до финальных проверок.

MoveClip принимает ID/start, expected_revision и exact-byte SHA; сервер использует
ту же TimelineMove-раскладку, один ProjectStore.Save и immutable history. При scenario
перестановка Actions и reflow клипов сохраняют материал, gaps/anchors и другие окна.
No-op и отмена не пишут. Конфликт/потерянный ответ сохраняют draft без повторной отправки.

- Явный --edit-project и grants каталога включают writer; read-only режим сохранён.
  Backend удерживает OS lease; Python commit берёт тот же lease. После явного
  --migrate-project старый Python get/commit отклоняет schema2 даже после release.
  --recover-project восстанавливает durable intent один раз. Protocol2/Contract1.
- ISceneService подключает прежний SceneView к Enerit в move-only режиме.
  Медиа/trim/export ещё не подключены; Python HTTP/CLI работают со schema1.
  Проверки используют изолированные синтетические копии, авторские данные не менялись.
- 34 новых cases. Полные non-incremental D/R: по **338 passed, 0 failed, 5 skipped**;
  Python **288 tests, OK**; published Release EXE **16 passed, 0 failed**.
  Сборки0 errors, 24 generated warnings Enerit:19 CS1591/5 CS8669 (четыре новых
  метода добавили четыре прежних XML-doc предупреждения, подавления нет).
- Сквозной raster/IPC без Computer Use: настоящий EXE/Mithril/Enerit/ProjectStore,
  Cobalt SceneView, scale1/1.5/2, Escape, одна запись, конфликт точных байтов,
  lost reply и reload. Межъязыковой lease, concurrent commands и crash release прошли.
  Native/physical/DPI и CPU MP4 media-путь этим не закрыты.
- Все созданные UI fixtures/процессы освобождены; GPU/ComfyUI/native QA не запускались.
  Исходники TrueMoon и его пакеты не менялись.

Далее — адаптер HTTP/CLI общего сервиса и backend media resolver/preview/export.
[План](Plan.md#backend-move-ipc) · [команды, evidence и границы](src/Verification/BackendMove.md).

<a id="ui-raster-harness"></a>
## STUDIO-UIQA1 — raster-стенд без Computer Use, 17.11.2026

Добавлены тестовый RasterWindow/IWindowController, настоящие SceneView и ProjectWindow
из Cobalt/IFactory, CPU Skia с фиксированными OFL-шрифтами и PNG/manifest evidence.
Routed drag/Escape/focus/resize проверяются вместе с данными и командами;
loading/error/reload, close/veto/error/cancel и disposal — отдельными сценариями.

- 18 новых checks. Полные Debug/Release: каждый **304 passed, 0 failed, 5 skipped**.
  Non-incremental builds: 0 errors, прежние 20 generated warnings Enerit;
  новых предупреждений нет. Temp cleanup отдельно: 6 passed в Release.
- На logical scale 1/1.5/2 создаются реальные PNG. Кириллица и Ё проверены;
  draft меняет пиксели клипа, отмена возвращает их без записи, release отправляет
  одну команду с expected_revision, конфликт сохраняет черновик.
- Font/native SHA, версии и результаты освобождения дерева/session сохраняются
  в manifest. PNG просмотрены; некоторые служебные символы не покрыты тестовым
  default font, длинный inspector-текст обрезается. Межверсионные goldens и полная
  visual acceptance не заявлены; native/physical/DPI и CPU MP4 остаются отдельно.
- UI-сервисы здесь управляются doubles. Настоящий Enerit/backend проверен
  существующими отдельными process tests; единый сквозной raster/IPC case впереди.
  Новых native окон/QA-сессий, GPU/ComfyUI и авторских данных этот этап не использует.
- 56 production-входов backend-этапа совпали по SHA. Studio **1.2611.16.3-alpha**
  сохранена: только тесты/тестовые assets и документация.

Далее — [STUDIO-BACKEND2](Plan.md#backend-readonly), общий сервис и передача writer.
[Запуск, матрица и evidence](src/Verification/UIRaster.md) · [инструкция](src/UITesting.md).

16.11.2026 — документация [STUDIO-UIQA-DOC](Plan.md#ui-testing-guidance):
закреплены [правила UI-проверок](src/UITesting.md) и общая инструкция фреймворка,
добавлены ссылки из AGENTS/README/QA. Сверены API, тестовые примеры и ссылки;
новых запусков build/test/native нет. На дату этого документационного этапа raster fixture/тестовый host ещё
предстояли (реализованы выше в STUDIO-UIQA1); ранее открытая visual/physical приёмка сохраняет свои границы.
Версия Studio 1.2611.16.3-alpha не менялась (документация).

<a id="backend-readonly"></a>
## STUDIO-BACKEND1 — backend того же EXE и чтение через Enerit, 16.11.2026

Studio **1.2611.16.3-alpha**; TrueMoon **1.2611.16.1-alpha**, SDK11/net11/runtime-async сохранены.
Добавлены три exact-version пакета: Enerit, его generator и Mithril, SHA/nuspec
из ENG7B3 сверены; полный локальный набор теперь 12 архивов.

`--project <каталог> --config <workspace.json>` открывает read-only окно,
`--inspect-project` читает без окна. Mithril запускает backend-экземпляр того же EXE;
Enerit проверяет роль, версии, parent/owned PID и capability перед OpenProject.
Корень выбирает доверенный launcher; protected/disabled legacy/reparse запрещены,
write grants пусты. Schema 1/2 читается без миграции и recovery. HTTP-редактор
и его существующее владение записью сохранены; новые монтажные команды ещё впереди.

- Новые backend checks: Passed 39, Failed 0, Skipped 0. Полные Debug/Release:
  каждый Passed 286, Failed 0, Skipped 5. Publish process/IPC: Passed 7, Failed 0.
- Полные D/R builds: 0 errors, по 20 generated warnings Enerit (15 CS1591, 5 CS8669).
  XML docs — [задача ENE6e](../TrueMoon/src/docs/enerit/PLAN.md#ene6e-generated-xml-docs);
  nullable context уже в backlog модуля. Предупреждения не подавлены.
- Реальные own-child startup/stop, failure cleanup, owner exit/crash, сохранность
  другого одноимённого процесса и reconnect с ревизией 11→12 прошли; deadline и отмена проверены.
- Прежняя изолированная копия Клэр: schema1/revision55, 55 sources/62 takes/2 windows,
  SHA неизменен. Авторский проект и медиа не затронуты.
- Cobalt создаёт окно; UiSession/routed input подтверждают снимок и перечитывание.
  Native QA 0abc7b377d504d60a4eaaebc11a5662c остановлена по ID, потомков нет.
  Computer Use отказал в активации окна; визуальная native-приёмка остаётся открытой.
  QA lifecycle: 13 Python checks, OK. GPU/ComfyUI не запускались.

Далее — [STUDIO-BACKEND2](Plan.md#backend-readonly): одна прикладная команда с
expected_revision и явная передача writer на копии. Длинный таймлайн, DPI/keyboard
и изолированная аппаратная отмена Escape сохраняются отдельными пунктами.
[Запуск, тесты и границы](src/Verification/BackendReadOnly.md).

<a id="clip-move-within-segment"></a>
## STUDIO-MOVE — перенос целого клипа, 16.11.2026

Studio Version=1.2611.16.2-alpha, следующий дневной UTC rev после 1.2611.16.1-alpha.
Перед выбором номера сверена remote main: 002a47b0d7fbc0e2b2959a11bdf11791cafefc7e.
Version зафиксирована до финальной проверки; SDK/net11/runtime-async и закреплённая
TrueMoon 1.2611.16.1-alpha сохранены. Python product labels читают общую Version.

Drag тела клипа с порогом 4 px ведёт локальный черновик; линейка и короткий клик
остаются seek, края — trim. Отображаются перестановка и reflow соседей сценария
с сохранением gap/anchors, либо свободная допустимая позиция plain timeline.
Одна запись update_clip передаёт только id/start_frame и исходный expected_revision;
source in/out, speed, take, ID и окно сохраняются. No-op и отмена не пишут проект.
409/ошибки/неопределённый ответ сохраняют черновик и требуют discard/reload,
автоматического retry нет. Действующий HTTP API и schema проекта не менялись.

- 57 новых deterministic cases: расчёт раскладки, сохранность материала,
  routed gesture/cancel/capture/geometry, no-op, 409/503/422 и повреждённый ответ.
- Полные non-incremental D/R builds: 0 warnings / 0 errors.
  Каждый suite: Passed: 247, Failed: 0, Skipped: 5. Новый opt-in HTTP case
  отдельно: Passed: 1, Failed: 0, Skipped: 0. Python HTTP/version — 10 tests, OK.
- Реальный Python HTTP на синтетической QA-копии: перенос 6 → 7, одна history/undo,
  точные предыдущие байты; отмена не пишет. Внешняя правка подняла revision до 8,
  устаревший перенос вернул 409 без потери внешней правки; discard/reload прочитал 8.
- CPU MP4: 24 кадра/24 fps, проверены 18 кадров материала и 6 чёрных;
  max MAE=5.8259491 < 8. JSON, окна/связи/история и SHA исходных MP4 сохранены.
  Все три собственные QA-сессии остановлены по ID, tool sessions завершены.

Основная приёмка ограничивалась routed input/HTTP/CPU; дополнительная native QA
описана ниже. Полные keyboard/DPI, длинная шкала и latency остаются открытыми;
старые native/device результаты не переносятся на этот этап.
Авторские проекты, GPU/ComfyUI и код TrueMoon не затронуты. Далее — длинный
таймлайн и физический ввод, затем выбранный backend/IPC с одним владельцем записи.
Дополнение native QA после push 871e451: mouse drag в настоящем Release-окне
прошёл, 6 → 7, одна запись/undo/history и точные прежние байты. Обратный drag
сохранил 8. После ручной попытки Escape JSON/SHA, revision=8, history и POST не
изменились. Escape остановил Computer Use и мог вызвать FocusLost, поэтому
изолированная native-приёмка Escape не заявляется. QA остановлена, процессы/порт
освобождены. [Подробности](src/Verification/ClipMove.md#проверка-настоящего-окна--16112026).

[План](Plan.md#clip-move-within-segment) · [проверки и границы](src/Verification/ClipMove.md).

<a id="dotnet11-framework-refresh"></a>
## STUDIO-NET11 — переход на .NET 11, 16.11.2026

Этап выполнен: SDK 11.0.100 / TF и TestsTF=net11.0 / LangVersion=latest /
runtime-async=on. Studio Version=1.2611.16.1-alpha; зависимость TrueMoon закреплена
на 1.2611.16.1-alpha. Все девять архивов приняты с SHA/nuspec проверкой из
ENG7B3 manifest; повторный импорт immutable. SkiaSharp 4.156.1 и matching extended
native DLL доставлены в publish. Microsoft.NET.Test.Sdk 18.12.0, xUnit 2/VSTest;
legacy dotnet-xunit удалён. Исходники TrueMoon не менялись/не пересобирались.

Правило версии уже совпадало с TrueMoon: x.yyMM.d.rev[-postfix], UTC и независимый
дневной счётчик, одно повышение на production-набор до финальной проверки.
Remote main при выборе номера — bf40a5c5409e67fa883fec09b49599f78e985921,
Version=0.1.0.1-alpha; условие override сохранено, автоматического bump при build нет.
Python launch/bootstrap/health/Server header читают общий props; HTTP/schema/IPC
versions не менялись. Исправлен прежний потерянный exit code точки входа:
RunStudioAsync возвращал 2 при неверных аргументах, но Program не передавал его ОС.

- Debug и Release: Passed: 190, Failed: 0, Skipped: 4 каждый.
  Полные non-incremental D/R с generated sources/XML docs и CS1591-as-error:
  0 warnings / 0 errors, по 7 generated sources.
- Python: 288 tests, OK; узкий HTTP-набор 10 tests, включая общую версию.
- Отдельная свежая JSON-копия Клэр: 1 passed, schema 1 → 2, ревизии 55 → 56 → 57,
  ID/история/неизвестные данные и SHA авторского исходника сохранены.
- Native lifecycle: 1 passed, 11 окон, 882 кадра resize/seek. Playback: 1 passed,
  скорости 1×/0.5×/2×, реальное аудиоустройство, cancel/drain. CPU MP4: 216 кадров,
  RMSE=0.0055880039; проект и 4 медиа SHA сохранены, POST=0, Jobs нет.
- Независимый снимок восстановлен с пустым cache; Release publish, net11 runtime,
  единая версия deps и native SHA проверены. Обе QA-сессии остановлены по ID,
  процессы и tool sessions завершены. Symbolic links остаются skip (Windows 1314).

Это приёмка Windows x64/framework-dependent текущего HTTP-прототипа. Полные
physical keyboard/DPI/media, VFR/несколько клипов, AV latency и исходная причина
0xC0000005 открыты. Backend/IPC, переключение владельца записи и автоматическая
миграция авторских проектов не выполнялись. GPU и авторские медиа не затронуты.
[План](Plan.md#dotnet11-framework-refresh) · [команды, evidence и границы](src/Verification/DotNet11.md).

## Правило нумерации поставок — 15.11.2026

В [инструкциях](AGENTS.md#versioning) принята схема `x.yyMM.d.rev[-postfix]`,
дата UTC, дневной счётчик с 1 и одно повышение версии production-набора до
финальных проверок. Источник — `src/Directory.Build.props`; версия зависимости
TrueMoon и версии контрактов учитываются отдельно. Это только документация:
текущая версия, Python/HTTP-метки и соседние незакоммиченные изменения сохранены.
Проверены согласованность правила, ссылки и diff; build/test/GPU не запускались.
Результаты последующих разделов относятся к указанным в них прежним проверкам.

## ProjectStore, запись и явная миграция — 10.11.2026

Добавлена DLL TrueMoon.Tales.Studio.Persistence: codec schema 1/2 и ProjectStore
Open/Migrate/Save/Recover. Открытие не пишет; миграция отдельно переводит schema 1
в envelope 2 с полным legacy_document. ID/связи сохраняются, неизвестные поля
schema 2 сопоставляются по стабильным ID и сохраняются при изменениях.

Запись проверяет expected_revision, точный SHA baseline и локацию, сохраняет
предыдущие байты в Production/History и применяет File.Replace. Эксклюзивный
lease координирует сотрудничающие экземпляры; journal требует явного recovery
после неопределённого результата commit. Отмена до intent сохраняет исходник,
после intent выполняется завершение/recovery без повторной ревизии.
Действуют явные write roots и protected roots; пути JSON не дают файловых прав.

Прошли 34 новые synthetic проверки. Изолированная JSON-копия Клэр прошла
55 → 56 → 57: 55 источников, 62 дубля, 2 окна, 0 действий/клипов. История точная,
seed и SHA авторского исходника сохранились; A–B–A проверен отдельной синтетикой.
Debug/Release всего решения — по 190 passed, 0 failed, 4 skipped. Из skipped:
native/FFmpeg, отсутствующая Windows-привилегия symbolic link и opt-in копия,
которая отдельно дала 1 passed. Пересборка Release — 0 ошибок/предупреждений.

Авторские проекты и медиа не менялись, GPU/UI не запускались. Текущий Python
API ещё schema 1; подключение прав Workspace и backend/IPC остаётся отдельным
этапом. Для реальной миграции нужен остановленный прежний владелец записи.
[API, commit/recovery, границы и доказательства](src/ProjectStore.md).

## C#-контракты и чтение текущего формата — 10.11.2026

Добавлена DLL TrueMoon.Tales.Studio.Contracts: version=1 DTO действий, источников,
дублей, окон и клипов, JSON-кодек транспорта и структурная проверка ссылок.
Поддерживаются несколько источников/клипов у одного действия, повторное
использование источника и независимые ID действия и клипа. EXE остаётся один.

LegacyProjectReader читает schema_version=1 в памяти. Сценарный замысел и последний
допустимый монтаж сохраняются отдельно; проект без timeline не получает
сценарные сегменты из производственных групп. Полный OriginalDocument сохраняет
неизвестные поля, пути, историю и генерационные данные после освобождения входа.
Отсоединённые от черновика сохранённые размещения получают явные diagnostics.

Итоговый узкий набор — 60 passed, 0 failed. Debug/Release всего решения —
по 156 passed, 0 failed, 2 skipped (опциональные native и FFmpeg/audio).
Пересборка Release — 0 ошибок и 0 предупреждений. Проверки используют
синтетические DTO/JSON в памяти; UI, устройства и GPU не запускались.

JSON контрактов не является форматом Studio.project.json. Адаптер записи,
миграция, транзакции expected_revision и новые монтажные команды ещё предстоят;
текущий UI/API и авторские проекты остаются на прежней схеме.
[API контрактов, границы и команды проверок](src/ProjectContracts.md).

## Действия, источники и монтаж — 09.11.2026

Принята целевая модель: сценарий → сегменты → блоки-действия; библиотека хранит
источники и дубли, монтаж — клипы в окнах тех же сегментов. Действие допускает
несколько источников и несколько склеек, источник используется повторно.
Плановое и фактическое время разделены, фиксированное окно сохраняется.

Определения и правила совместимости собраны в [ProjectModel.md](ProjectModel.md).
Обновлены AGENTS, оба README, архитектура, план, сценарная/монтажная документация,
описание API и инструкции агентам. В плане оставлены открытыми новый контракт,
связи нескольких источников/клипов, группировка и миграционная приёмка.

Это документационное решение. JSON проектов, текущие команды API/CLI и код
не менялись; авторские данные и исторические отчёты сохранены. Проверены новые
Markdown-ссылки/якоря, терминология и форматирование; runtime/native/GPU и
медиапроверки не запускались.

<a id="cobalt-generator-requests"></a>
## Заявки Cobalt: исправления завершены во фреймворке — 09.11.2026

Владелец Cobalt закрыл обе заявки как `completed` в задаче COB6e:
[короткие hint names](../TrueMoon/src/docs/cobalt/HISTORY.md#cob6e-generator-2026-11-09) и
[XML docs служебной регистрации](../TrueMoon/src/docs/cobalt/HISTORY.md#cob6e-generator-2026-11-09).
Hint names ограничены 128 символами и имеют стабильный SHA-256 полного ключа;
публичные registration/Init получили XML summary. Runtime/lifetime контракты сохранены.

В TrueMoon проверены Debug/Release: generator 96/96, runtime/adapter 179/179;
независимый потребитель локального пакета `0.2.5.2-alpha` — 9 generated sources,
11 проверок графа/cleanup, 0 ошибок и предупреждений. Emit/XML docs/CS1591-as-error
и отрицательный контроль собственного CS1591 прошли.
[Команды и границы проверки владельца](../TrueMoon/src/docs/cobalt/HISTORY.md#cob6e-generator-2026-11-09).

**Приёмка Studio завершена 09.11.2026:** `StudioTrueMoonVersion` обновлён на
`0.2.5.2-alpha`, полный набор из 9 пакетов собран `Update-TrueMoonPackages.ps1`
из текущего TrueMoon в локальный feed (`src/.local/truemoon-feed`, SHA-256 manifest).
Debug и Release — по 90 passed, 0 failed, 2 опциональные интеграции пропущены.
Полная Release-сборка — 0 предупреждений: прежние два CS1591 из generated-регистрации
исчезли. Отдельно `EmitCompilerGeneratedFiles=true` + `WarningsAsErrors=CS1591`
в Debug и Release: 7 generated-файлов записаны на Windows, ошибок нет (CS0016 по
hint names не воспроизводится), `Init` имеет XML summary. Отрицательный контроль
собственного недокументированного public-члена даёт ошибку CS1591. Студийный
Cobalt graph/lifetime/cleanup повторно прошли в этих же запусках.
Типы `TrueMoon.Argentis.SplitView`/`SplitOrientation` доступны в установленном
пакете Argentis `0.2.5.2-alpha` (проверено рефлекссией по lib DLL). Native UI
Studio не запускался; подключение `SplitView` в `StudioLayout` остаётся открытым
этапом UI-UX05. Внешняя публикация пакетов по-прежнему не заявлена.
Исторические результаты 07.11 сохранены.

## Заявка Alloy: разделители реализованы во фреймворке — 09.11.2026

Получен результат `STUDIO-20261107-5d593644` / `ui.resizable-panes`:
`TrueMoon.Argentis.SplitView` реализован и проверен владельцем Alloy.
[результат поставки](../TrueMoon/src/docs/alloy/HISTORY.md#split-view-2026-11-09),
[условия поставки](../TrueMoon/src/docs/alloy/HISTORY.md#split-view-2026-11-09),
[API и ограничения](../TrueMoon/src/docs/alloy/SPLIT_VIEW.md).

Framework/local-delivery scope завершён: horizontal/vertical panes, min/max,
pointer capture/cancel, клавиатура и retained state. Проверена локальная поставка
`0.2.5.2-splitview.20261109.1`; внешняя публикация обычной версии этим не заявлена.
Framework test/native/package результаты принадлежат TrueMoon и не являются
новой проверкой Studio.

**Интеграция Studio остаётся открытой:** подключение в `StudioLayout` выполнено
09.11.2026 после приёмки пакетов `0.2.5.2-alpha`: цепочка из трёх `SplitView`
(навигация/инспектор/монтаж), скрытие панелей переподключает цепочку без
пересоздания контролов, размеры — UI state с восстановлением по «Восстановить
панели». `SplitViewLayoutTests`: Debug/Release — всего 96 passed, 0 предупреждений.
[Результат и границы](src/WindowMenus.md#разделители-панелей--09112026).
Физический ввод, настоящее окно, тема и скриншотная сверка с Aether — отдельная
приёмка по QASessions; native UI этими запусками не проверялся. Следующий шаг —
[UI-UX05](Plan.md#ui-ux05--дизайн-ui-из-truemoon--aether).
Этой записью изменены Plan/Status, код компоновки Studio и её тесты;
проекты, GPU и процессы фреймворка не затрагивались.

## Модель запуска одного EXE — 07.11.2026

Уточнены архитектура и план: один TrueMoon.Tales.Studio.exe запускается как
UI-экземпляр и средствами фреймворка как служебный backend-экземпляр. Все
backend-сервисы размещаются внутри служебного экземпляра, связь — Enerit IPC,
создание и освобождение сервисов — Cobalt. Отдельный backend EXE не создаётся;
Program остаётся общей минимальной fluent-композицией.

Это согласованная целевая модель; запуск двух ролей ещё не реализован. Текущий
C# UI работает через HTTP с Python-сервисом. Обновлены критерии готовности IPC,
владения экземпляром, остановки/перезапуска и поставки одного EXE. Проверены
изменённые Markdown-ссылки и согласованность документов; runtime, native и GPU
проверки для этой правки документации не запускались.
[Архитектура](Architecture.md#целевая-модель-запуска) ·
[Порядок перехода](Plan.md#прототипы-и-порядок-перехода).

## Native-падение: диагностика и повторы — 07.11.2026

Исходный 0xC0000005 в HostedUiWindow.Tick не воспроизведён. Причина остаётся
неизвестной; исправление runtime/движка не заявляется. На том же Release DLL
прошли startup, кадр вперёд, playback, popup/Escape, максимизация/восстановление,
сворачивание/активация и отдельный проход с пятью full GC. Два интерактивных
прохода завершены по дедлайну, поэтому не считаются штатным закрытием.

Отдельный native-тест прошёл 10 циклов App start/stop во время загрузки и после
кадра, затем 40 секунд resize/seek/GC: 880 кадров, все 11 окон закрылись штатно.
Дампа не появилось: повторного unhandled native exception не было. Это ограниченный
smoke, полная медиаматрица, DPI и длительный авторский монтаж не проверялись.

QA-контроллер теперь сохраняет полный Windows exit status и поддерживает
локальный ProcDump внутри своей Job, без установки глобального crash handler.
Добавлен явный ограниченный CheckNativeQA; обычные тесты окна не открывают.
Python lifecycle — 12/12. Итоговые Debug/Release — по 90 passed, 0 failed,
2 optional skipped. Аудит шести сессий: собственные процессы завершены,
проект/два MP4 неизменны, POST/Jobs нет. Подробности, точные тесты и команды:
[отчёт native-диагностики](src/NativeCrash.md). Причина AV остаётся в Plan.md.

## Композиция App и владение HTTP — 07.11.2026

Program содержит только fluent-композицию UseStudioServices / UseStudioWindow /
RunStudioAsync. Проверка CLI и типизированные StudioOptions находятся в Configuration,
настройка окна — в Presentation. HTTP-сервис создаётся Cobalt через конструктор,
сам создаёт HttpClient/handler и освобождает их. Сохранены локальный endpoint,
таймаут 10 с, запрет proxy/redirects и прежние аргументы/exit code 2.

Debug/Release — по Passed: 90, Failed: 0, Skipped: 1. Проверены generated-граф,
singleton, отмена запросов и однократный Dispose handler при sync/async завершении,
очистка при ошибке конструктора и старта App, CLI до конфигурации сервисов.
Release-exe с неверными аргументами возвращает 2 и подсказку. Полная Release-сборка
прошла: 0 ошибок, два прежних CS1591 генератора Cobalt; новых предупреждений нет.

Native smoke не пройден: QA 67873a7bab504dca94ca16cd2e68f265, порт 64290,
код 1, ui.log — 0xC0000005 в TrueMoon.Alloy.Hosting.HostedUiWindow.Tick.
Причина не установлена, дефект HTTP/DI или движка не заявляется без воспроизведения.
Computer Use затем остановлен физическим Esc; новых UI-действий/запусков не было.
Контроллер завершил сессию stopped/ui-exit; владелец и все зарегистрированные
потомки отсутствуют. Проект и SHA двух MP4 сохранились, POST/Jobs нет.
Полная медиаматрица не повторялась; дальнейшая UI-приёмка остаётся открытой.
[Композиция, владение, тесты и команды](src/README.md#композиция-app-и-владение-http).

## DI на Cobalt — 07.11.2026

Studio переведена с Microsoft DI на штатный Cobalt через App.RunAsync.
UseStudioServices собирает граф: generated singleton-модель, стили и фабрики
окна/тайтлбара; registration factories передают runtime-параметры HTTP/FFmpeg.
Генератор включён в приложении и поставляется пакетом Cobalt. Adapter reference
и его версия удалены, пакетный граф и скрипт feed теперь используют 9 пакетов
TrueMoon одной версии 0.2.5.1-alpha; Microsoft DI в assets/deps отсутствует.

Добавлены четыре headless-кейса: реальный Cobalt resolver и generated-конструкторы,
singleton identity, start/stop, общая модель разных View и sync/async disposal с
отменой запроса и сохранением заимствованного HttpClient. Debug/Release — по
Passed: 71, Failed: 0, Skipped: 1. Полная Release-сборка — 0 errors, 2 CS1591
из служебной регистрации Cobalt. Собственных предупреждений нет.

Подтверждены ограничения generator: слишком длинные hint names при диагностическом
emit на Windows и отсутствие XML docs у module initializer. Обычная сборка работает,
предупреждения не подавляются. Опубликованы отдельные входящие заявки:
[hint names](../TrueMoon/src/docs/cobalt/PLAN.md#cob6e-generator-consumer-fixes) и [XML docs](../TrueMoon/src/docs/cobalt/PLAN.md#cob6e-generator-consumer-fixes).
Код движка, планы и текущая работа его владельцев не изменялись.

Release-окно открыло изолированную сцену и показало FRAME 00. Alt+F4 завершил UI
и сервер с кодом 0, stopped/ui-exit; сессия 01e5543800ba450899a1dd663bd2fd92,
порт 54630. JSON проекта и SHA двух MP4 сохранились, POST/Jobs нет. Проверена
смена DI и lifecycle окна; полная медиаматрица повторно не запускалась.
[Регистрации, точные тесты и команды](src/README.md#di-на-cobalt).

## Структура C#-решения — 07.11.2026

Код прототипа разложен по каталогам `Models`, `Editing`, `Infrastructure`,
`Media` и `Presentation` (`Scene`/`Shell`). Пространства имён соответствуют
каталогам; `Program.cs` остаётся точкой входа и регистрации зависимостей.
Общие модели вынесены из HTTP-клиента и расчёта аудио. Playback-часть модели
окна размещена рядом с основной как `SceneViewModel.Playback.cs`. Тесты
сгруппированы по тем же областям, общая fixture находится в `Support`.

Сравнение с исходными файлами подтвердило сохранность тел типов и методов:
изменены размещение, namespace/using и выделены два файла моделей.
Debug/Release — по `Passed: 67, Failed: 0, Skipped: 1`, без предупреждений
и ошибок сборки. Реальная аппаратная интеграция в этом переносе не запускалась;
предыдущая медиапроверка остаётся историей этапа ниже. Приложение/QA-серверы
не запускались. Следующая функциональная задача — перемещение целых клипов
и длинный таймлайн. [Карта каталогов и команды](src/README.md#структура-c-решения).

## Непрерывный просмотр и звуковая волна — 07.11.2026

В C#-окне реализованы воспроизведение выбранного CFR-клипа со звуком,
пауза/продолжение и повтор после последнего кадра. Волна строится по тому же
миксу native-аудио, музыки и событий, который слышен при просмотре. Сохраняются
mute/gain/stream, позиции и правила скорости действующего проекта. Видео
следует счётчику звукового устройства; очередь ограничена тремя кадрами.
Подготовка выполняется вне UI-потока с отменой и дедлайном. Seek/trim/смена
клипа/потеря фокуса/закрытие останавливают собственные медиа-ресурсы.

Debug и Release: по 67 passed, 0 failed, без предупреждений; одна аппаратная
интеграция по умолчанию пропускается и отдельно прошла на живой QA-сцене.
Проверены FFmpeg при 0.5×/1×/2×, PCM, реальное звуковое устройство и отмена
заполненной очереди. На изолированном проекте штатный CPU MP4 дал 216 кадров
при 24 fps; четыре контрольных кадра соответствуют источнику, RMSE PCM/AAC
0.005588, событие 880 Hz попало в нужный интервал. Проект/исходники сохранились,
POST и Jobs отсутствуют. Python production API и исходники TrueMoon не менялись.

В настоящем Release-окне видны волна, ход до последнего кадра и «Конец клипа»;
кнопка паузы удержала FRAME 435, Enter продолжил с той же позиции. Routed-тест
Space прошёл, физическое нажатие в автоматизации не подтвердило паузу и остаётся
клавиатурной приёмкой. VFR, вся сцена со стыками/переходами/титрами, полный
звуковой скоростной набор, DPI и измерение AV-задержки ещё не проверены.

QA работает только на синтетической копии с Job, дедлайнами и явным stop.
Проверки жизненного цикла — 10/10. Окна, серверы и собственные проверочные
процессы завершены. Новых подтверждённых ограничений TrueMoon в этом срезе нет.
[Реализация, точные тесты, команды и границы](src/Playback.md).

## Shift+F10 и drag/trim таймлайна — 07.11.2026

Исправлен контекст Shift+F10: меню выбирается по строке дубля/клипа или рабочему
контролу в фокусе; Escape возвращает фокус тому же элементу. Добавлены drag
курсора и обоих краёв выбранного клипа с захватом указателя, кадровой сеткой,
локальным черновиком и одной записью при отпускании. Левый край сохраняет
правый, учитываются скорость, доступная длина источника, соседи и закрепление.
Escape/потеря захвата/resize отменяют жест. Конфликт и ошибка сохраняют черновик
без повтора записи. Частые запросы кадров объединяются, устаревшие не показываются.

В решение включён тестовый проект: Debug и Release — по 23/23, без ошибок и
предупреждений. В настоящем Debug-окне Shift+F10 показал команды дубля B;
перемотка не изменила проект. Три trim-жеста дали ровно три POST и ревизии
5 → 6 → 7 → 8, конечный источник/положение `[2,12)`, 10 кадров. Повторное
открытие показало FRAME 02. Второй клип, сегменты, assets и исходники сохранились,
история 5/6/7 присутствует, SHA двух исходных MP4 совпали, Jobs не созданы.
Последняя Release-сборка отдельно подтвердила drag и одну запись левого края.

Штатный CPU-экспорт QA-ревизии 8: 24 кадра при 24 fps, все 16 кадров занятых
участков совпали с ожидаемыми номерами источника; промежутки чёрные, звук
тестовой беззвучной сцены имеет нулевой пик. Проект остался побайтно прежним.
Проверка при 1× без речи, переходов и титров; полная медиаприёмка остаётся открытой.
Окна и серверы обеих QA-сессий завершились вместе, проверочные процессы/порты
освобождены. Python API и исходники движка не изменялись; GPU не запускался.
[Поведение, точные тесты, команды и границы](src/TimelineDrag.md).

## Очистка процессов native QA — 07.11.2026

После проверки exe/команды/времени создания остановлены два оставшихся Python
сервера и окно Studio. В `src/Verification/WindowMenusQA.py` добавлен управляемый
запуск: общий Windows Job Object для сервера/UI/потомков, registry, 15-минутный
лимит, 45-секундный таймаут готовности, контроль запускающей оболочки,
`--status` и `--stop`. Остановка сначала запрашивается у контроллера; если
он не завершился за 7 секунд, применяется проверенная принудительная остановка.
Очистка выполняется и при аварии контроллера; повторное использование PID
защищено проверкой точного времени создания и exe на том же process handle.
AGENTS требует завершать собственные QA-сессии перед финальным ответом.

Все 10 проверок [жизненного цикла QA](src/Verification/test_qa_session.py)
прошли: очистка потомков с сохранением постороннего процесса, авария
контроллера, EOF/ошибка назначения в Job Object, защита устаревшего PID/exe,
таймаут старта и работы, ошибка запуска UI, выход оболочки и явная остановка.
Дополнительно обычное закрытие настоящего Debug-окна завершило QA-сервер
и контроллер (`stopped/ui-exit`, код 0). Отмена tool session через Ctrl+C
прервала контроллер без записи `stopped`, но Windows завершила его группу,
а `--status` показал `inactive`; сохранённый `running` не означает живой процесс.
В конце проверки 07.11.2026 независимая сверка WMI не обнаружила
Python/Studio/FFmpeg от проверок; QA-порты 59260, 51762, 54344, 59191
и 58550 больше не слушали. Проверочные tool sessions завершены.
Авторские проекты, GPU и код production C# не затронуты; .NET повторно не собирался.
[Команды, точные тесты и границы](src/QASessions.md).

## Последние изменения и проверки

- **Повторная проверка меню.** Правый щелчок, Escape, размещение у края и закрытие снаружи прошли; при прежнем проходе ответ API совпал до/после, ревизия 7. Найденный тогда дефект Shift+F10 исправлен и проверен текущим этапом выше. Раскрытие/сворачивание тайтлбара проверены, плавность 180-мс перехода по одиночным снимкам не измерялась; popup отдельной анимации не имеет. [История](src/WindowMenus.md#повторная-проверка-меню--07112026) · [Исправление](src/TimelineDrag.md).

- **Панели, тайтлбар и основные сценарии доработаны.** Штатные MenuBar/OverlayHost TrueMoon, меню Файл/Правка/Вид/Клип и контекстные команды. Навигация и инспектор занимают рабочую высоту, действия сохранения закреплены; доступны режим просмотра и скрытие панелей. Подтверждены два клипа (включая один дубль), просмотр альтернативы, переход по полосе, F10/Ctrl+S, Dark/Light и 880×640. Закрытие защищает черновик; «Остаться» сохраняет его, «Сохранить и закрыть» дожидается записи. Проверочная ревизия 5 → 6 → 7, финальный участок `[3, 8)`. Второй клип, история и SHA MP4 сохранены, Jobs отсутствует. Debug/Release — 0 ошибок и предупреждений. [Отчёт и границы](src/WindowMenus.md).

- **Первое окно на Argentis оформлено.** Сценарий и дубли, превью, инспектор, обзор монтажа, Dark/Light и собственный frame TrueMoon. Модель отделена от View/style; создание через App/DI-фабрику. Debug/Release — 0 ошибок и предупреждений. Проверены размеры 1280×820 и 880×640, разворачивание, покадровый шаг, черновик/отмена и смена темы. Сохранение через UI дало `[1, 8)`, ревизию 4; повторное открытие показало кадр 01. История и SHA двух MP4 сохранены, Jobs отсутствует. Разделители и интерактивная шкала остаются следующими задачами. [Отчёт](src/WindowDesign.md).

- **Пакеты TrueMoon обновлены до `0.2.5.1-alpha`.** Собран локальный набор из десяти пакетов, добавлены NuGet.Config с маршрутизацией TrueMoon в локальный feed и скрипт подготовки пакетов. Все результаты сборки движка направлены в `src/.local/`; исходники TrueMoon не редактировались. Восстановление и сборки Studio Debug/Release прошли с 0 предупреждений и 0 ошибок. Проверены единая версия графа, SkiaSharp `4.155.0`, SHA-256 доставленной native DLL и отказ CLI при неверных аргументах без открытия окна. Первоначальная проверка пакетов не включала окно; последующая HTTP-проверка описана в отчёте окна. Непрерывное воспроизведение остаётся открытым. [Воспроизведение сборки и ограничения](src/README.md).
- **В план включён UI-UX05.** Дизайн новой Studio следует общему дизайн-коду Argentis и редактору Aether: композиция панелей, Dark/Light, семантические роли, состояния полей и компактный инспектор. Первое окно реализовано и проверено в указанном срезе; полная визуальная и клавиатурная приёмка остаётся открытой. [Задачи и критерии](Plan.md#ui-ux05--дизайн-ui-из-truemoon--aether).

- **Прототип Argentis через HTTP.** На изолированной копии открыта сцена с двумя MP4 при постоянных 24 кадрах/с. Номера внутри изображений подтвердили шаг вперёд и назад. Обрезка `[0, 8) → [1, 3)` подняла ревизию с 3 до 4. После повторного открытия сохранились двухкадровый участок и кадр 01 на входе. История ревизии 3 совпала с исходным проектом побайтно, SHA-256 обоих MP4 совпали. Сборка Debug прошла без ошибок и предупреждений, прошли пять HTTP-тестов таймлайна. [Запуск и границы проверки](Verification/Argentis.Prototype.md).
- Монтажный MP4 новых генераций сохраняется в каталоге проекта `video/` с номером `RunNN`. Дубль появляется в карточке блока, native AV и последний кадр остаются в задании. Прошли 287 Python-тестов, включая повторный сбор и восстановление после сбоя сохранения. [Сохранение дублей](README.md#данные-и-восстановление).
- В браузере на отдельном тестовом проекте открыты три точки входа. Из карточки сегмента «Изменить блок» открывает сценарную форму. «Материалы и промпт» открывает «Исходник», где доступны постановка, референсы, опоры и дубли. Выбор клипа на шкале переключает инспектор на «В монтаже» и открывает доступ к «Участку и скорости».
- В форме «Изменить блок» рядом с описанием находятся выбор дубля и вход в него. Ряд клипов на шкале подписан «Блоки». Это два места, где подписи могут смешивать сценарную правку с монтажной. Точки входа описаны по текущим подписям. [Где редактировать](Scenario.md#где-редактировать).

## История перехода на C# и TrueMoon · срез STUDIO-MOVE

Текущий сценарный редактор описан [выше](#studio-scenario-library). Следующие два пункта
сохраняют контекст приёмки 16.11.2026 и не задают актуальную очередь.

- **Текущий этап.** Через Python HTTP API работают открытие, drag/trim, Shift+F10, непрерывный просмотр выбранного CFR-клипа со звуком, waveform и пауза/продолжение. После STUDIO-MOVE: Studio `1.2611.16.2-alpha`, TrueMoon `1.2611.16.1-alpha`, net11.0/runtime-async=on; DI — Cobalt, HTTP принадлежит сервису, Debug/Release — по 247 passed и 5 ожидаемых skipped. Перенос целого клипа внутри сегмента проверен routed input/HTTP/CPU MP4. Видео имеет ограниченную очередь и следует sample clock; реальный FFmpeg/устройство/CPU MP4 проверены на изолированной сцене. VFR, монтаж нескольких клипов и отзывчивость длинной шкалы остаются открытыми. [Результат](src/Playback.md). [DI и lifecycle](src/README.md#di-на-cobalt).
- **Следующий шаг.** Измерение отзывчивости длинной шкалы и физическая приёмка переноса клипа. Довести клавиатурную/DPI и полную медиаприёмку, включая физический Space, стыки/переходы/титры и AV-задержку. Регулируемые панели остаются заявкой владельцу Alloy. Отдельный C#-сервис через Enerit следует за этапом HTTP. [Порядок перехода](Plan.md#прототипы-и-порядок-перехода).

## Готовность по этапам

Таблица объединяет результаты Python/Web и настольной Studio. Для каждой
возможности использована приёмка в указанном контуре. Возможности
настольного редактора подробно описаны [выше](#studio-editor-workspace).

| Этап | Сделано | Что остаётся |
|---|---|---|
| UI-00/01, UI-06A/B | Локальное приложение, импорт материалов, карточка сегмента, фиксированные окна, отдельные вкладки референсов и опор | Сверить импорт и тайминг авторских проектов в UI-05 |
| UI-02 | В Python/Web проверен контрольный GPU-дубль. В настольной Studio Full Transfer прошёл подготовку, staging, запуск, остановку, открытие после сбоя и сохранение MP4 на фикстурах. [Приёмка](#studio-full-transfer-run) | Реальный GPU-прогон настольного Full Transfer, остановка под нагрузкой, пресеты черновика и финала |
| UI-03A/B | Внешний агент через чат, API и CLI. Контекст, задания по блокам и сегментам, история и защита от конфликта | Встроенный помощник, MCP, сравнение предложенных правок и выборочное применение |
| UI-04, UI-08A | Монтаж видео и звуковых событий, музыка и маркеры, обрезка, постоянная скорость, уплотнение, переходы через чёрный, кириллические титры, черновой и финальный MP4 | Затухание звука и приглушение музыки под реплики. Сохранённые стили титров, смешивание клипов и переменная скорость |
| UI-UX01–04 | Верхняя навигация с поиском и «Ассетами», правый инспектор, подсказки к кнопкам. Регулируемая высота и плотность таймлайна, перемотка, масштаб, привязки и повтор стыка. Сравнение и замена дубля в выбранном монтажном участке. Кадры стыков доступны [в раскадровке](#studio-plan-joins) | Повтор из сравнения кадров и предупреждение о зависимости Motion Context при замене |
| UI-05 | Предпросмотр и MP4 сверены на копиях Клэр и опенинга. На длинной шкале Клэр проверены восстановление и просмотр диапазона. У таймлайна есть список проблем с переходами и обновлением | Сверить полные авторские монтажи после их сборки |
| UI-06/07 | Настольный пилот главы 14 на 48 секунд. Проверены привязка к версии главы, аниматик, раскадровка, стыки сцен и планов, версии эталонов и фактическая опора дубля. [Приёмка](#studio-reference-versions) | Авторская приёмка расширенного эпизода после UI-08 |
| UI-08 | Роли, версии и SHA записи. Связанные субтитры и проверка звука в рабочем просмотре, аниматике и MP4 на копии главы 14. [Приёмка](#studio-voice-subtitles) | Выбор финальной озвучки и авторская приёмка |
| UI-09 | Сравнение ревизий и снимков заданий, выборочная подготовка Full Transfer. [Приёмка](#studio-job-snapshots) | Пакетная очередь после одиночной GPU-приёмки |
| UI-10 | Просмотр от курсора, буфер PCM, выборочные прокси и экспорт XML. [Прокси](#studio-ui10-selective-proxies) · [Экспорт XML](#studio-ui10-interchange) | Замеры на более тяжёлых материалах по потребности проекта |
| UI-11 | Диагностика, ZIP, восстановление и повторный MP4 эпизода главы 14 на 4:39,9. [Контрольный эпизод](#studio-ui11-chapter14-episode) | Авторская приёмка фрагмента, финальной озвучки и видеоматериалов |

Предыдущие проверки в браузере покрыли широкую и узкую компоновку, переходы из списка готовности, замену дубля с сохранением окна, отмену и конфликт ревизии, подсказки при наведении и с клавиатуры. После подсказок прошли 162 Node-теста. Сверка звука, титров и переходов в полном MP4 авторских проектов остаётся в UI-05. [Контрольный GPU-дубль](Verification/Control.Run01.Report.md) · [Проверки экспорта](Verification/DraftExport.v1.Report.md).

## Рабочие видеопроекты

19.11.2026, сверка сохранённых Studio.project.json для планирования
[приёмки UI-05](Plan.md#studio-author-pilot).

- **Клэр, schema1, ревизия 55.** Два окна, сохранённая музыка, 55 источников
  и 62 дубля. На сохранённой шкале 0 клипов. [Пилот на копии](#studio-clair-pilot).
  [План ролика](../TrueMoon.Tales.Videos/Clair/Plan.md).
- **Опенинг, schema1, ревизия 1.** 37 источников и 34 дубля. В сохранённом
  JSON монтажные окна и клипы отсутствуют. [Пилот на копии](#studio-opening-pilot).
  [План ролика](../TrueMoon.Tales.Videos/Opening/Plan.md).

Сверены структура и счётчики авторских JSON. Доступность выбранных
медиа и экспорт подтверждены на копиях UI-05. Ревизия 34 остаётся
историческим ориентиром для `Test1` и `CL-000A`.
