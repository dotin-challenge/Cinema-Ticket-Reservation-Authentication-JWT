Result - PR #2 ([Solution] Cinema Ticket JWT Auth - arash-mosavi)

Language: [فارسی](./result.fa.md) | English

Author: @arash-mosavi
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/2

Summary:
- Implements JWT auth with issuer/audience/lifetime validation and explicit role/scope claims.
- Uses EF Core InMemory with seeded Admin/User and BCrypt hashing.
- Enforces `tickets:reserve` scope and Admin + `screenings:write` for screening creation.
- Adds refresh token rotation and revocation endpoints.
- Comprehensive integration tests cover auth, screenings, and tickets flows.

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 92 | 32.20 | Core flows match requirements; policies applied consistently. |
| Security Best Practices | 25% | 88 | 22.00 | Signing key via env var, BCrypt, refresh token rotation. |
| Code Quality & Readability | 20% | 88 | 17.60 | Clear layering, DI, and focused services. |
| Tests / Negative Scenarios | 10% | 90 | 9.00 | Strong integration coverage for 401/403/refresh flows. |
| Documentation | 5% | 90 | 4.50 | Detailed README with setup, endpoints, and security notes. |
| Submission Speed | 5% | 70 | 3.50 | Second accepted PR by creation time. |
| **Total** | **100%** |  | **88.80** |  |

Strengths:
- Uses env-var signing key and validates issuer/audience/lifetime with zero clock skew.
- Refresh token rotation and revocation are implemented and tested.
- README documents claims, endpoints, and seed users clearly.

Areas to Improve:
- Consider also enforcing role on ticket reservation (currently scope-only).
- Add input validation for request DTOs (model validation or FluentValidation).
- Include a simple run script or sample `JWT_SIGNING_KEY` setup in `.env` for local ease.
