Result - PR #8 (Cinema Ticket JWT Auth - m.saljoughi)

Language: [فارسی](./result.fa.md) | English

Author: @ShahryarSaljoughi
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/8

Summary:
- Clean-architecture layout with Auth/Screening/Ticket layers and JWT token generation.
- Token generation uses `AuthSettings`, but required config is missing from `appsettings.json`.
- JWT validation is incomplete (no signing key configured in Program).
- Ticket reservation endpoint is only `[Authorize]` and does not enforce the required scope.
- Documentation exists but describes a different configuration layout than the code.

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 40 | 14.00 | Missing scope enforcement on tickets and incomplete JWT config. |
| Security Best Practices | 25% | 50 | 12.50 | BCrypt present, but validation/signing config is incomplete. |
| Code Quality & Readability | 20% | 60 | 12.00 | Clean layering, but wiring/config mismatches. |
| Tests / Negative Scenarios | 10% | 10 | 1.00 | No tests included. |
| Documentation | 5% | 40 | 2.00 | README exists but does not match actual config keys. |
| Submission Speed | 5% | 0 | 0.00 | Not eligible (core spec deviations). |
| **Total** | **100%** |  | **41.50** |  |

Strengths:
- Uses modern `JsonWebTokenHandler` and DI-friendly design.
- Role and scope policies are defined in the application layer.
- Clean project separation across API/Application/Infrastructure.

Areas to Improve:
- Add required JWT configuration (`AuthSettings` with signing key, issuer, audience) to config.
- Enforce `tickets:reserve` scope on ticket reservation.
- Align README endpoint paths and settings with the actual code.
