Result - PR #5 ([Solution] Cinema Ticket JWT Auth - shahramafshar)

Language: [فارسی](./result.fa.md) | English

Author: @ShahramAfshar
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/5

Summary:
- Implements JWT auth with role+scope policies and a layered architecture.
- JWT includes `sub`, `role`, `scope`, and `iat`, with issuer/audience and expiry in the token.
- Scope names use dot notation (`tickets.reserve`, `screenings.create`) instead of the required colon format.
- Token signing uses `JWT_SECRET` env var, but validation reads `Jwt:Key` config, causing a key mismatch by default.
- Unit and integration tests are present but likely fail due to the signing key inconsistency.

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 45 | 15.75 | Scope names and signing-key mismatch break spec behavior. |
| Security Best Practices | 25% | 55 | 13.75 | BCrypt used and validation configured, but key handling is inconsistent. |
| Code Quality & Readability | 20% | 70 | 14.00 | Clear layering and DI, but config wiring needs cleanup. |
| Tests / Negative Scenarios | 10% | 50 | 5.00 | Tests exist, yet likely fail due to JWT key mismatch. |
| Documentation | 5% | 70 | 3.50 | README explains structure and flows (Farsi). |
| Submission Speed | 5% | 0 | 0.00 | Not eligible (core spec deviations). |
| **Total** | **100%** |  | **52.00** |  |

Strengths:
- Includes role- and scope-based authorization policies.
- Uses BCrypt hashing and JWT validation parameters.
- Provides unit and integration test scaffolding.

Areas to Improve:
- Align scope names to `tickets:reserve` and `screenings:write`.
- Use a single signing key source for both token creation and validation.
- Move secrets to environment/user secrets and remove placeholders from config.
