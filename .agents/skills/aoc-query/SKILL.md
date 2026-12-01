---
name: AoC Query
description: >-
  Common instructions for querying Advent of Code with curl.
---

# Query Advent of Code with curl

Shared setup and conventions for any `curl` request to Advent of Code.

Advent of Code has no official public API; these are HTTP requests to the
website. Send a valid `session` cookie and an identifying `User-Agent`, and
don't hammer the server.

## Base URL

```
https://adventofcode.com
```

All requests go to this origin. Only send your `session` cookie to
`https://adventofcode.com`.

## Authentication

- Advent of Code identifies you with a `session` cookie set on
  `adventofcode.com`.
- The cookie **name** is `session`.
- The cookie **value** is your personal session token. Treat it like a
  password.
- Send it with `curl -H "Cookie: session=${SESSION_COOKIE}"`.

## `.env`

Get the token from a project-root `.env` file:

```sh
# .env — gitignored; never commit
SESSION_COOKIE=your-adventofcode-session-cookie-value
```

- Keep `.env` out of version control; add `.env` to `.gitignore`. Never put
  the value in commits, logs, notes, or shared output.

### Loading `.env`

`curl` has no built-in `.env` support. Choose one:

- **Source the file** (bash/zsh; `set -a` exports every assignment; only
  source a `.env` you trust):

  ```sh
  set -a
  . ./.env
  set +a

  : "${SESSION_COOKIE:?SESSION_COOKIE is not set in .env}"
  ```

- **Extract just `SESSION_COOKIE`:**

  ```sh
  SESSION_COOKIE=$(grep -E '^SESSION_COOKIE=' .env | cut -d= -f2- | tr -d '"\r')
  ```

Do **not** use `curl --cookie .env` / `-b .env`: `.env` is not a Netscape
cookie-jar file.

## `curl` conventions

Use a safe, quiet curl invocation:

```sh
curl --fail --silent --show-error  \
  --cookie "session=${SESSION_COOKIE}" \
  --user-agent "aoc-query-skill/1.0 (+your-contact-info)" \
  URL
```

- `--user-agent ...` / `-A`: Advent of Code asks for an identifying
  User-Agent that includes contact info. Pick a stable name for your tool;
  don't impersonate `aoc-mcp` or a browser.


## URL formatting

- **Full year:** `2024`, not `24`.
- **Day:** `1`..`25`, not zero-padded in the URL, e.g. `1`, `2`, `10`.
- **Day not available / future day / wrong year:** request fails; don't retry
  in a tight loop.

## Common endpoints

Task-specific skills fill in details; common website routes are:

- `GET  /{year}` — year calendar; star info.
- `GET  /{year}/day/{day}` — puzzle page (HTML), not the personal input.
- `GET  /{year}/day/{day}/input` — **personal** puzzle input.
- `POST /{year}/day/{day}/answer` — submit an answer; form fields `level`
  (`1` or `2`) and `answer`.

These are website routes, not a stable public API. Keep requests minimal.

## Rate limiting

- Don't hammer Advent of Code. Make the smallest request that answers the
  question; don't retry in a tight loop.

## Errors

- `curl` exits `0` only on a successful transfer; with `--fail`, HTTP
  `4xx/5xx` exits non-zero. Capture stderr for a short error summary.
- Typical causes: missing/empty `SESSION_COOKIE`, invalid/expired `session`
  cookie, not logged in, wrong `year`, `day` not available, wrong level,
  rate limiting, or non-`adventofcode.com` URL.
- On error, report a concise `curl` error summary. **Do not** print
  `$SESSION_COOKIE`, request headers containing it, or `.env` contents.

## Security

- Never echo/print `$SESSION_COOKIE`; never pass `curl --verbose` /
  `--trace` / `-v`, which would print the `Cookie` header.
- Never put the token on the shell command line; pass
  `-b "session=${SESSION_COOKIE}"` with the value sourced from `.env`.
- Send the `session` cookie only to `https://adventofcode.com`.
