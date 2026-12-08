# Лабораторная работа 3. Прототип Tower Defense

Учебный 3D-прототип на Godot 4.7 .NET и C#. Цель игрока — защищать ядро от ползающих врагов.

## Запуск и управление

Откройте `project.godot` в Godot .NET и нажмите F5. Для сборки C# из терминала используйте `dotnet build`.

- **WASD** — движение. Мышь задаёт направление прицеливания, **ЛКМ** — выстрел.
- **E** — показать чертёж. **1–4** — установить выбранную башню на его место.
- **5** в режиме строительства — поставить врага для проверки боя.
- **Esc** — выйти во время матча.

## Сцены

- `Scenes/GameField.tscn` — игровое поле с игроком, ядром, башней, врагами и экраном поражения.
- `Scenes/Player.tscn` — персонаж с камерой, здоровьем и управлением. `blueprint.tscn` — предпросмотр размещения.
- `Scenes/Core.tscn` — неподвижное союзное ядро. Его уничтожение приостанавливает матч и показывает экран поражения.
- `Scenes/EnemyTower.tscn` — ползающий враг Crawler. Ищет союзные цели, движется к ним и наносит контактный урон через `DamagingComponent`.
- `Scenes/Tower1.tscn`–`Tower4.tscn` — четыре неподвижные башни. У каждой свой силуэт и сцена снаряда.

| Башня | Силуэт | Снаряд и эффект |
| --- | --- | --- |
| 1 | Капсула | `bullet.tscn` — обычный урон при столкновении |
| 2 | Прямоугольная призма | `explosion_bullet.tscn` — прямое попадание и урон врагам в радиусе |
| 3 | Сужается кверху | `freeze_bullet.tscn` — урон и временное замедление |
| 4 | Расширяется кверху | `chain_lightning_bullet.tscn` — до двух скачков на ближайшие цели с уменьшением урона |

## Компоненты

| Класс | Назначение |
| --- | --- |
| `ControllerComponent` | Управляет игроком, его выстрелом и размещением объектов |
| `HealthComponent` | Хранит здоровье, принимает урон и подаёт сигнал `Died` при гибели |
| `VisibilityComponent` | Ищет цели противоположной команды в области обнаружения |
| `MoveComponent` | Двигает врага к цели и хранит время действия замедления |
| `ShootComponent` | Получает цель и создаёт назначенную сцену пули по таймеру выстрела |
| `Bullet` | Перемещает снаряд вперёд и хранит ссылку на компонент урона |
| `DamagingComponent` | Обрабатывает столкновения и передаёт урон здоровью цели |
| `ExplosionComponent` | Использует отдельную область для поиска целей вокруг прямого попадания |
| `FreezeComponent` | Наносит урон и передаёт замедление в компонент движения цели |
| `ChainLightningComponent` | Выбирает ближайшую ещё не задетую цель для каждого скачка |
| `GameManager` | Следит за гибелью ядра и переключает игру в состояние поражения |

## UML компонентов

```mermaid
classDiagram
    Node <|-- HealthComponent
    Node <|-- ControllerComponent
    Node <|-- MoveComponent
    Node <|-- ShootComponent
    Node <|-- Node3D
    Node3D <|-- Bullet
    Node3D <|-- GameManager
    Node3D <|-- Area3D
    Area3D <|-- VisibilityComponent
    Area3D <|-- DamagingComponent
    DamagingComponent <|-- ExplosionComponent
    DamagingComponent <|-- FreezeComponent
    DamagingComponent <|-- ChainLightningComponent
    Bullet *-- DamagingComponent
    ShootComponent ..> VisibilityComponent
    ShootComponent ..> Bullet
    ControllerComponent ..> Bullet
    MoveComponent ..> VisibilityComponent
    FreezeComponent ..> MoveComponent
    DamagingComponent ..> HealthComponent
    GameManager ..> HealthComponent : Died
```
