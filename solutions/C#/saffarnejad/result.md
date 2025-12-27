Result - PR #6 ([Solution] Cinema Ticket JWT Auth - Saffarnejad)

Language: [فارسی](./result.fa.md) | English

Author: @Saffarnejad
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/6

Summary:
- Implements JWT auth with issuer/audience/lifetime validation and BCrypt hashing.
- Policies enforce scopes for tickets and screenings; Admin-only screening creation is enforced.
- Admin tokens only include `screenings:write`, and ticket reservation policy requires role `User`.
- This prevents Admin users from reserving tickets, which is required by the spec.
- Integration tests cover login, 401/403, and basic flows.

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 60 | 21.00 | Admin cannot reserve tickets due to role/scope logic. |
| Security Best Practices | 25% | 60 | 15.00 | BCrypt and validation are present, but secret key is committed. |
| Code Quality & Readability | 20% | 70 | 14.00 | Clear controllers/services and error handling. |
| Tests / Negative Scenarios | 10% | 70 | 7.00 | Integration tests cover core flows and 401/403. |
| Documentation | 5% | 75 | 3.75 | README documents endpoints and usage. |
| Submission Speed | 5% | 0 | 0.00 | Not eligible (core spec deviation). |
| **Total** | **100%** |  | **60.75** |  |

Strengths:
- Good integration test coverage for auth and endpoint access.
- JWT includes `sub`, `iat`, `role`, and `scope` claims.
- Error responses are consistent with 401/403 handling.

Areas to Improve:
- Allow Admin to reserve tickets (include `tickets:reserve` and relax role requirement).
- Move the JWT signing key out of `appsettings.json`.
- Add explicit validation for required input fields (e.g., model validation attributes).
