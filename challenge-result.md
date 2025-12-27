# Challenge Result Report

Language: [فارسی](./challenge-result.fa.md) | English

Repository: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT
Assessment Date: 2025-12-27

This report aggregates PR evaluations for the challenge based on the repository README and the per-PR result files under `solutions/C#/<username>/`.

## Evaluation Criteria

| Criteria | Weight |
| --- | ---:|
| Correctness (role + scope enforced) | 35% |
| Security Best Practices | 25% |
| Code Quality & Readability | 20% |
| Tests / Negative Scenarios | 10% |
| Documentation | 5% |
| Submission Speed | 5% |

Notes
- Submission Speed uses discrete scoring (1st=100, 2nd=70, 3rd+=40) and is applied only to accepted PRs.

## Reviewed Pull Requests

| PR | Title | Author | Created (UTC) | Link |
| --- | --- | --- | --- | --- |
| #1 | [Solution] Cinema Ticket JWT Auth - youneskoopaee | @yooneeskoopaee | 2025-12-15T11:08:51Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/1 |
| #2 | [Solution] Cinema Ticket JWT Auth - arash-mosavi | @arash-mosavi | 2025-12-15T12:44:01Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/2 |
| #3 | [Solution] Cinema Ticket JWT Auth - KevinMKM | @KevinMKM | 2025-12-15T15:37:14Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/3 |
| #4 | [Solution] Cinema Ticket JWT Auth - parsapanahpoor | @parsapanahpoor | 2025-12-15T23:42:35Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/4 |
| #5 | [Solution] Cinema Ticket JWT Auth - shahramafshar | @ShahramAfshar | 2025-12-16T20:22:23Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/5 |
| #6 | [Solution] Cinema Ticket JWT Auth - Saffarnejad | @Saffarnejad | 2025-12-17T20:58:13Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/6 |
| #7 | [Solution] Cinema Ticket JWT Auth - habib-asgharzade | @habib-asgharzade | 2025-12-22T23:30:25Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/7 |
| #8 | Cinema Ticket JWT Auth - m.saljoughi | @ShahryarSaljoughi | 2025-12-23T03:15:14Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/8 |

## Per-PR Summaries

- PR #1 (@yooneeskoopaee): `solutions/C#/yooneeskoopaee/result.md`, `solutions/C#/yooneeskoopaee/result.fa.md`
- PR #2 (@arash-mosavi): `solutions/C#/arash-mosavi/result.md`, `solutions/C#/arash-mosavi/result.fa.md`
- PR #3 (@KevinMKM): `solutions/C#/KevinMKM/result.md`, `solutions/C#/KevinMKM/result.fa.md`
- PR #4 (@parsapanahpoor): `solutions/C#/parsapanahpoor/result.md`, `solutions/C#/parsapanahpoor/result.fa.md`
- PR #5 (@ShahramAfshar): `solutions/C#/shahramafshar/result.md`, `solutions/C#/shahramafshar/result.fa.md`
- PR #6 (@Saffarnejad): `solutions/C#/saffarnejad/result.md`, `solutions/C#/saffarnejad/result.fa.md`
- PR #7 (@habib-asgharzade): `solutions/C#/habib-asgharzade/result.md`, `solutions/C#/habib-asgharzade/result.fa.md`
- PR #8 (@ShahryarSaljoughi): `solutions/C#/m.saljoughi/result.md`, `solutions/C#/m.saljoughi/result.fa.md`

Accepted PRs: #1, #2, #4

## Final Leaderboard

| Rank | PR | Author | Total | Accepted |
| --- | --- | --- | ---:| --- |
| 1 | #2 | @arash-mosavi | 88.80 | Yes |
| 2 | #4 | @parsapanahpoor | 83.50 | Yes |
| 3 | #1 | @yooneeskoopaee | 68.35 | Yes |
| 4 | #6 | @Saffarnejad | 60.75 | No |
| 5 | #3 | @KevinMKM | 54.00 | No |
| 6 | #5 | @ShahramAfshar | 52.00 | No |
| 7 | #7 | @habib-asgharzade | 44.75 | No |
| 8 | #8 | @ShahryarSaljoughi | 41.50 | No |

## Top 3 Highlights

- PR #2 (@arash-mosavi): complete JWT validation, refresh token rotation, strong integration tests and README.
- PR #4 (@parsapanahpoor): full claims compliance, robust policy checks, extensive docs and tests.
- PR #1 (@yooneeskoopaee): correct policy setup and earliest submission; needs cleanup of tests and docs.

Observations
- Secrets in config and committed credentials were a common security deduction across multiple PRs.
- Scope naming mismatches and missing required claims were the most frequent correctness issues.
- Several solutions included build artifacts (`bin/`, `obj/`) or IDE files that should be excluded.
