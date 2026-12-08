# TheDeepHearth

Atmospheric first-person prototype on Unity 6 (URP): weapons, turrets, enemies,
interactive doors, pooled projectiles and PSX-style post-processing.

> **Это портфолио-срез кода.** Сцены, префабы и art-ассеты не коммитятся,
> поэтому проект не собирается из клона. Играбельная сборка будет в Releases.

## Что реализовано

- **Оружие:** `Base_Weapon` → `Raycast_Weapon`, `Projectile_Weapon`, `Overlap_Weapon`
- **Турели:** `Turret_Behaviour`, `Turret_Projectile_Logic`
- **Враги:** `Enemy`
- **Игрок:** `Player_Controller`, `Player_OverLap_Attack`
- **Взаимодействия:** двери (`OpenDoorAnim`), кнопки (`Trigger_Button`)
- **Инфраструктура:** `ObjectPool`, `GlobalEventManager`, `TimeTickSystem`
- **Рендер:** PSX Shader Kit, вода с отражениями, GPU instancing

## Структура

```
Assets/Main/Scripts/
├── Weapon Scripts/     база + raycast/projectile/overlap
├── Turrets Scripts/    поведение и снаряды турелей
├── Enemy Scripts/      враги
├── Player Scripts/     контроллер, атака, свет
├── Trigger Scripts/    двери и кнопки
├── Global Scripts/     EventBus, пул, тики
└── UI Scripts/         HP, затемнение
```

## Стек

Unity 6 (6000.0.68f1), URP, C#, Input System, Shader Graph, TextMeshPro, Git.

## Статус

Вертикальный срез: бой, турели, враги и взаимодействия работают в локальной
сцене; 54 сцены и тяжёлые ассеты остаются вне репозитория.

## Лицензия

MIT — см. [LICENSE](LICENSE).
