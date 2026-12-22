# ADR 0043: Visual Identity from the Goldbarth Design System

## Status

Accepted

## Context and Problem Statement

The M9 redesign (v1.9.0) gave the web client one design-token scale (#202) and two first-class themes (#203).
The values on that scale were the client's own: a slate-blue palette, Aptos/Segoe UI with a system fallback, 8-24px radii, gradients and drop shadows on page panels.
The README badges still carried an older warm palette, the docs site ran on the stock DocFX look with its default logo, and the diagrams used Mermaid's default lavender theme.
So the repository showed four unrelated looks, none of them the author's.

The author keeps a personal design system (Goldbarth, v2) for the portfolio, the blog, the GitHub profile and the READMEs of the newer repositories.
The question was whether ServiceDeskLite adopts it, and how far: a system written for a portfolio does not cover everything a service desk needs.

## Decision Drivers

- **One identity across the repository**: app, README, docs site and diagrams should read as one product.
- **The token scale already exists**: #202 made every colour, radius and elevation a token, so a re-skin is a change of values, not of markup.
- **Honesty about gaps**: where the design system has no role the app needs, say so, rather than bending a role it does have.
- **No third-party requests for fonts**: the docs site and the app serve their own font files.

## Decision Outcome

**Adopt the Goldbarth design system's values on the existing token scale; extend it only where the app needs a role the system does not define, and record each extension here.**

- **Colour.**
  Its roles map onto the existing token records in `DesignTokens`: `bg` to the page background, `surface` to set-off areas, `text` / `text-secondary` / `text-tertiary` to the text tones, `line` / `line-soft` to borders, `accent` to primary, info and labels.
  Dark stays the primary theme; light uses the system's light values, which do not invert the teal project surface.
- **One status colour.**
  Open states (New, Triaged, In Progress) wear the teal tag, Waiting is neutral, Resolved and Closed step back to the rest tone.
  The chip's icon and word carry the state, as #204 already required.
- **Type.**
  IBM Plex Sans for content, IBM Plex Mono for references, labels, dates and counts, in two weights (400, 500).
  The subset files are self-hosted, in `wwwroot/fonts` for the app and `docs/template/fonts` for the docs site.
  Labels are uppercase mono with wide tracking.
- **Shape and depth.**
  One radius per class: 4px for surfaces, 2px for chips and badges.
  Page panels are flat, bordered by lines; only what floats above the page (menus, dialogs) keeps a shadow.
- **Marks.**
  The ServiceDesk Lite wordmark heads the README as a dark/light `<picture>` pair; the product icon is the favicon, the home-screen icon, the app-bar mark and the docs-site logo.
- **Badges and diagrams.**
  README badges follow the system's shields.io rules.
  The README's architecture diagram is Mermaid on the teal project surface, which reads on GitHub's light and dark backgrounds alike; the docs diagrams use a light theme on the same palette.

### Extensions beyond the design system

- **Danger.** The system has no error role. `#f2a097` (dark) and `#a8322a` (light) were derived to meet 4.5:1 on their ground; they carry errors and the Critical priority.
- **Warning.** The system reserves amber for the personal accent and rules it out as a status. Warnings in the app (an unavailable search mode, for example) still need a caution tone, so they reuse the amber hue. This is a conscious deviation.
- **Type scale.** The system's web sizes (17px body, 48px display) are set for reading pages. The app keeps its own denser sizes and takes only the families and weights.

## Consequences

- **Positive:** app, README, docs site and diagrams share one identity; the change is confined to token values, a few stylesheets and the docs template, and `DesignTokenTests` still guards the scale.
- **Positive:** the docs site loads no third-party fonts.
- **Negative:** the design system and this repository can drift; a change of a system value has to be copied here by hand.
- **Negative:** Plex Mono runs wider than the previous fallback, so dense rows needed tightening (board-card headers wrap rather than overflow).
- **Negative:** the diagram SVGs embedded via `<img>` cannot load web fonts and render in a system sans-serif.
