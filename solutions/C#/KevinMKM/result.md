Result - PR #3 ([Solution] Cinema Ticket JWT Auth - KevinMKM)

Language: [فارسی](./result.fa.md) | English

Author: @KevinMKM
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/3

Summary:
- Implements a clean-architecture layout with JWT auth, role checks, and scope-based policies.
- Seeds an Admin user and issues access tokens via a dedicated JWT service.
- Uses custom scope handler, but scope names differ from the challenge (`ticket:reserve`, `screening:create`).
- JWT claims omit required `sub`/`userId` and `iat` claims.
- Tests are minimal (single 401 case).

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 55 | 19.25 | Scope names and required claims deviate from spec. |
| Security Best Practices | 25% | 55 | 13.75 | BCrypt is used, but JWT secret is committed in config. |
| Code Quality & Readability | 20% | 75 | 15.00 | Clear layering and DI usage. |
| Tests / Negative Scenarios | 10% | 20 | 2.00 | Only a single unauthorized test; no positive/403 cases. |
| Documentation | 5% | 80 | 4.00 | README is detailed with setup and API usage. |
| Submission Speed | 5% | 0 | 0.00 | Not eligible (core spec deviations). |
| **Total** | **100%** |  | **54.00** |  |

Strengths:
- Clean architecture separation and clear module boundaries.
- Uses BCrypt hashing and JWT validation parameters.
- Detailed README with endpoint examples and JWT structure.

Areas to Improve:
- Align scope names to `tickets:reserve` and `screenings:write` and document claim format.
- Include required JWT claims (`sub`/`userId`, `iat`) per spec.
- Move JWT secret to environment variables or user secrets.
