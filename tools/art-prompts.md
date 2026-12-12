# 角色美术生成记录

v0.6.1 采用用户确认的竖直站姿版本。全身图 `Resources/art/rudeus-battle.png` 为 1024 × 1536 的透明 PNG。鼠灰长袍、黑色兜帽领、银色扣饰，以及带大魔石、同侧双木叉的傲慢水龙王都保留在定稿图中。头像 `Resources/art/rudeus-portrait.png` 以该定稿为参考，用内置 ImageGen 输出同版的方形肩部近景。

## v0.6.2 起始牌卡图

用内置 ImageGen 分别生成四张横向 4:3 插画。以定稿立绘为服装参考，使用统一的手绘轮廓、柔和阴影和古石遗迹背景。每张图直接填满卡面插画区，画面主体在缩小时仍可辨认。

| 资产 | 主体与构图 |
| --- | --- |
| `card-water-ball.png` | 向右发射的蓝色水球，球体由水纹、淡色浪花和弧形尾迹构成。 |
| `card-earth-wall.png` | 三块从地面升起的赭色土石板，前景以戴黑手套的手掌表现施法。 |
| `card-stone-cannon.png` | 一枚斜向飞出的长形岩弹，以少量碎石和金褐色尘土表现速度。 |
| `card-mana-circulation.png` | 鲁迪长袍的银扣和手部近景，青金两色魔力在手间绕回胸前。 |

## v0.7.0 卡池、事件和图标

用内置 ImageGen 绘制满版卡图图集和透明图标图集。卡图保留 v0.6.2 的手绘石制遗迹、鼠灰衣袖与黑手套。按面板绘制后，主要物件和运动方向位于各自的画框内。图标以深色轮廓和独立外形为主。

> Create one landscape 4:3 sprite sheet of nine original fantasy card illustrations in an evenly aligned three-column by three-row grid. Every cell contains its own edge-to-edge scene. Use matte hand-painted fantasy colors, clear contours, mossy ruins and warm rim light. Keep major silhouettes legible at 250 × 190 pixels. Omit borders, text, frames and gutters.

卡图按基础法术、水火改良、岩炮弹、控制、混合、魔力、预知、无咏唱、魔导铠和未来日记分组。未来日记的紫色光影、两套铠甲的金色和青色、岩炮弹分支的贯穿孔和碎裂尾迹均作为构图区分。事件用课室、训练场、档案室、工作台及道具表现地点，给右侧文本留出独立空间。

> Create one transparent square four-column by four-row sprite sheet of isolated fantasy inventory and status icons. Center each object in its own cell, with transparent air around it. Use recognizable silhouettes, painted highlights, dark contours and restrained teal and lilac accents. Omit badges, decorative frames and lettering.

水龙王图标单独参照已确认的青年立绘绘制。杖尖竖直，大魔石悬空，双木叉位于同侧，细环横过魔石。

## v0.1.1 历史提示词

以下为 v0.1.1 的历史提示词。当时使用内置 ImageGen 单独生成全身图和头像。

## 战斗全身图

Use case: stylized-concept. Create one production-quality transparent full-body 2D battle sprite for an original fan interpretation of young adult Rudeus Greyrat (around 18–20), a thoughtful male adventurer mage from Mushoku Tensei. Head-to-toe, slightly crouched natural ready stance in three-quarter side view facing screen-right, clear boots planted level, body and staff fully contained with about 8% transparent margin all around. Golden ash-blond swept layered hair with a small low tied tail, green eyes, lean athletic build. Cream high-neck linen tunic, fitted dark muted-teal and charcoal travel coat with split tails, warm russet leather belt, trousers and brown boots. Practical hand-carved dark wooden staff with a large pale cyan, faceted teardrop crystal held upright forward of the body; show one hand clearly grasping it. Strong readable game silhouette at small size, natural anatomy, friendly but focused expression, hand-painted fantasy illustration with clean dark contours, broad expressive cel-shading, limited subtle texture, warm key light and restrained teal rim accents. Use original pose and costume details; no copied frame, panel, official art, logo or title. True transparent alpha, no scene, ground shadow, particles, floating rocks, glow past the staff, lettering or extra objects. Portrait-oriented canvas. Keep the face sharp and readable and the character large enough to crop a head-and-shoulders icon later.

## 选人和界面头像

Use case: stylized-concept. Create a single transparent square head-and-shoulders game portrait, using the attached original full-body Rudeus Greyrat fan-art sprite as the identity and style reference. Keep the same young adult face, green eyes, swept warm ash-blond hair and small low tie, cream high-neck tunic, dark charcoal-teal coat, and restrained warm highlights. Make a crisp portrait at a slight right-facing three-quarter angle, calm and confident, centered with face fully readable when reduced to 72 pixels. Draw from the top of the hair to the chest, with shoulders forming a clean compact silhouette and 8% transparent breathing room. Use the reference only for the design; this is a fresh tightly composed headshot with the same hand-painted linework and cel-shading. True alpha around the character, no text, no staff in the crop, no lettering, border, emblem, gradient backdrop, or shadow outside the silhouette.
