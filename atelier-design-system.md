# Atelier — Premium Minimalist Design System

A Jira-inspired project management interface with a warm, premium visual identity built around muted olive, warm stone, soft ivory, and deep espresso.

## 1. Design direction

**Atelier — Quiet Luxury for Productivity**

The product should feel:
- Elegant without looking excessive.
- Minimalist without feeling empty.
- Warm rather than cold and corporate.
- Professional enough for enterprise project management.
- Distinctive through subtle color, typography, spacing, and details.

## 2. Core color identity

### Atelier Olive palette

| Name | Hex | Usage |
|---|---|---|
| Olive | `#68745B` | Primary brand color |
| Espresso | `#292923` | Primary text |
| Stone | `#A99F8D` | Secondary neutral |
| Ivory | `#F7F6F1` | App background |
| Sage | `#DCE3D4` | Soft supporting accent |
| Linen | `#ECE9DF` | Warm neutral surface |
| Moss | `#87947A` | Supporting green |
| Clay | `#BD8068` | Warm accent |
| Brass | `#B79A64` | Subtle highlight |

### Light-mode tokens

| Token | Hex |
|---|---|
| Primary | `#68745B` |
| Primary hover | `#56634A` |
| Primary subtle | `#E9EDE4` |
| Secondary | `#A99F8D` |
| Accent | `#BD8068` |
| Background | `#F7F6F1` |
| Surface | `#FFFFFF` |
| Surface elevated | `#F1EFE8` |
| Border | `#E6E3DA` |
| Border strong | `#D4D0C5` |
| Text primary | `#292923` |
| Text secondary | `#77766D` |
| Text muted | `#A5A195` |

### Background hierarchy

Use layered warm neutrals instead of a single white background:

- App background: `#F7F6F1`
- Main workspace surface: `#FFFFFF`
- Secondary surface: `#F1EFE8`
- Selected surface: `#E9EDE4`

This creates depth without relying on heavy shadows or excessive borders.

## 3. Semantic colors

Semantic colors communicate meaning and should not compete with the brand.

| Meaning | Foreground | Background |
|---|---|---|
| Success | `#52765C` | `#E8F0E7` |
| Warning | `#A77A36` | `#F6EEDD` |
| Danger | `#B45F53` | `#F7E9E5` |
| Information | `#78658A` | `#EFEAF3` |
| Neutral | `#77766D` | `#EFEEE9` |

## 4. Project-management status colors

### Task statuses

| Status | Color |
|---|---|
| Backlog | `#77766D` |
| To do | `#78658A` |
| In progress | `#68745B` |
| In review | `#A77A36` |
| Done | `#52765C` |

Suggested subtle backgrounds:

| Status | Background |
|---|---|
| Backlog | `#EFEEE9` |
| To do | `#EFEAF3` |
| In progress | `#E9EDE4` |
| In review | `#F6EEDD` |
| Done | `#E8F0E7` |

### Task priorities

| Priority | Color | Hex |
|---|---|---|
| Critical | Deep brick | `#A7473F` |
| High | Terracotta | `#BD8068` |
| Medium | Ochre | `#A77A36` |
| Low | Sage | `#87947A` |
| None | Stone grey | `#A5A195` |

Reserve deep brick red for genuinely critical issues. Avoid using red for every high-priority task.

## 5. Dark-mode tokens

Use a deep olive-charcoal atmosphere instead of pure black.

| Token | Hex |
|---|---|
| Background | `#22251F` |
| Surface | `#2D3129` |
| Elevated surface | `#34382F` |
| Secondary surface | `#383D32` |
| Primary | `#A6B58F` |
| Primary hover | `#B9C9A3` |
| Primary subtle | `#383D32` |
| Accent | `#D9A18B` |
| Border | `#41453B` |
| Border strong | `#55594D` |
| Text primary | `#F3F0E8` |
| Text secondary | `#B9B9AC` |
| Text muted | `#85877C` |

### Dark-mode semantic colors

| Meaning | Foreground | Background |
|---|---|---|
| Success | `#A6C49D` | `#303F31` |
| Warning | `#E0BC7F` | `#443A29` |
| Danger | `#DF9588` | `#472F2B` |
| Information | `#C0A7D1` | `#3C3345` |

## 6. Typography

Recommended font families:

- **Manrope** — page titles, dashboard headings, and important metrics.
- **Inter** — body text, labels, controls, and general UI.
- **JetBrains Mono** — issue IDs, technical references, and code-related metadata.

Suggested type scale:

| Element | Size |
|---|---:|
| Page title | 26–32px |
| Section heading | 18–22px |
| Body | 14px |
| Secondary text | 12–13px |
| Metadata | 11–12px |

## 7. Shape, spacing, and elevation

| Element | Recommendation |
|---|---|
| Small radius | 8px |
| Medium radius | 12px |
| Large radius | 16px |
| Extra-large radius | 20px |
| Buttons | 9–10px radius |
| Cards | 14–16px radius |
| Sidebar width | 250px |
| Main content padding | 28–32px |
| Borders | 1px warm neutral |
| Shadows | Very subtle |

Use whitespace to establish hierarchy. Avoid heavy shadows around every card.

## 8. Component color usage

- **Sidebar:** Ivory background, espresso text, olive selected navigation.
- **Topbar:** White background with a subtle bottom border.
- **Primary buttons:** Olive background with white text.
- **Secondary buttons:** White background with a stone border.
- **Kanban boards:** White cards on an ivory workspace.
- **Charts:** Olive, terracotta, muted plum, and ochre.
- **Notifications:** Semantic colors only.
- **Avatars:** Muted earthy colors; avoid highly saturated backgrounds.
- **Command palette:** Deep espresso/olive surface can provide a focused contrast.
- **Code panels:** Dark olive-charcoal surface.

## 9. Recommended color distribution

A useful starting point for the overall interface:

- 55% app background and open space.
- 25% surfaces and cards.
- 12% primary brand color.
- 8% supporting accents and neutral details.

Treat this as a visual guideline, not a strict measurement. Most screens should remain calm and neutral; olive should be recognizable without appearing everywhere.

## 10. CSS custom properties

```css
:root {
  /* Brand */
  --primary: #68745B;
  --primary-hover: #56634A;
  --primary-subtle: #E9EDE4;
  --secondary: #A99F8D;
  --accent: #BD8068;

  /* Backgrounds */
  --background: #F7F6F1;
  --surface: #FFFFFF;
  --surface-secondary: #F1EFE8;
  --surface-selected: #E9EDE4;

  /* Typography */
  --text-primary: #292923;
  --text-secondary: #77766D;
  --text-muted: #A5A195;

  /* Borders */
  --border: #E6E3DA;
  --border-strong: #D4D0C5;

  /* Semantic */
  --success: #52765C;
  --success-bg: #E8F0E7;
  --warning: #A77A36;
  --warning-bg: #F6EEDD;
  --danger: #B45F53;
  --danger-bg: #F7E9E5;
  --info: #78658A;
  --info-bg: #EFEAF3;

  /* Task statuses */
  --status-backlog: #77766D;
  --status-todo: #78658A;
  --status-progress: #68745B;
  --status-review: #A77A36;
  --status-done: #52765C;

  /* Shape */
  --radius-sm: 8px;
  --radius-md: 12px;
  --radius-lg: 16px;
  --radius-xl: 20px;
}

[data-theme="dark"] {
  --primary: #A6B58F;
  --primary-hover: #B9C9A3;
  --primary-subtle: #383D32;
  --secondary: #B9B09D;
  --accent: #D9A18B;

  --background: #22251F;
  --surface: #2D3129;
  --surface-secondary: #34382F;
  --surface-selected: #383D32;

  --text-primary: #F3F0E8;
  --text-secondary: #B9B9AC;
  --text-muted: #85877C;

  --border: #41453B;
  --border-strong: #55594D;

  --success: #A6C49D;
  --success-bg: #303F31;
  --warning: #E0BC7F;
  --warning-bg: #443A29;
  --danger: #DF9588;
  --danger-bg: #472F2B;
  --info: #C0A7D1;
  --info-bg: #3C3345;
}
```

## 11. Final design principles

1. Avoid generic blue or purple primary branding.
2. Avoid excessive gradients.
3. Avoid pure black typography everywhere; use espresso.
4. Avoid heavy shadows around every card.
5. Use whitespace to establish hierarchy.
6. Keep semantic colors consistent across the entire product.
7. Use olive as the recognizable signature of the application.
8. Keep light mode as the default experience.
9. Use dark espresso/olive combinations selectively for command palettes, code panels, onboarding moments, and focused productivity modes.

**Final direction:** a carefully designed, warm, premium project-management product—not another generic Jira reskin.
