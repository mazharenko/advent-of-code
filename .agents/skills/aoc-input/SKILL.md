---
name: AoC Puzzle Input
description: >-
  Retrieve your personal Advent of Code puzzle input for a given year and day
  using curl. Writes raw puzzle input to stdout. 
---
 
# Retrieve Advent of Code puzzle input with curl

Fetch your personal puzzle input for one Advent of Code day.

**Use with `aoc-query-input`.** 

Output is the raw puzzle input on **stdout**.

## Endpoint

```http
GET https://adventofcode.com/{year}/day/{day}/input
Cookie: session={SESSION_COOKIE}
```

- `year`: full event year, e.g. `2024`, not `24`.
- `day`: `1`..`25`, **not** zero-padded in the URL, e.g. `1`, `2`, `10`.
- Response body is the **raw puzzle input**. It is not the example input
  shown on the puzzle page.
- A valid `session` cookie (from `SESSION_COOKIE` in `.env`; see `aoc-query-input`)
  is required. Puzzle input is per-user.
- Personal input doesn't change for a year/day; don't re-fetch repeatedly.

## Retrieve with curl

```sh
YEAR=2024 
DAY=1

curl --fail --silent --show-error \
  --cookie "session=${SESSION_COOKIE}" \
  --user-agent "aoc-input-skill/1.0 (+your-contact-info)" \
  "https://adventofcode.com/${YEAR}/day/${DAY}/input"
```

## Verify

- Success: `curl` exits `0`, stdout contains only puzzle input, no HTML.
- Failure: `curl` exits non-zero with `--fail`; report a concise error
  summary. Don't print `$SESSION_COOKIE`.
