Result - PR #1 ([Solution] Cinema Ticket JWT Auth - youneskoopaee)

Language: [فارسی](./result.fa.md) | English

Author: @yooneeskoopaee
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/1

Summary:
- Implements JWT auth with issuer/audience/lifetime validation and custom scope authorization.
- Uses in-memory repositories with seeded Admin/User accounts and BCrypt password hashing.
- Reserve ticket is protected by `tickets:reserve` scope; screening creation requires Admin + `screenings:write`.
- Login returns access token with role and scope claims; register creates a basic user.
- Tests exist for login/reserve/admin access, but they don't match seeded credentials or request shapes.

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 82 | 28.70 | Policies enforce scope and Admin role where required. |
| Security Best Practices | 25% | 65 | 16.25 | BCrypt used; issuer/audience/lifetime validated, but signing key is committed in config. |
| Code Quality & Readability | 20% | 72 | 14.40 | Clean layering with services/repos; minor leftovers (weather endpoint, duplicate middleware). |
| Tests / Negative Scenarios | 10% | 35 | 3.50 | Tests target auth flows but use wrong credentials/fields so likely fail. |
| Documentation | 5% | 10 | 0.50 | No README under the solution folder. |
| Submission Speed | 5% | 100 | 5.00 | Earliest accepted PR. |
| **Total** | **100%** |  | **68.35** |  |

Strengths:
- Scope-based authorization handler is clear and reusable.
- JWT includes `sub`, `role`, `scope`, `iat`, `iss`, `aud`, and expiry via descriptor.
- Consistent 401/403 behavior via policies and `[Authorize]` usage.

Areas to Improve:
- Move JWT signing key to user secrets or environment variables (do not commit).
- Fix tests to use seeded credentials and correct request fields.
- Remove generated build artifacts (`bin/`/`obj/`) and stray endpoints from the solution folder.
