Result - PR #7 ([Solution] Cinema Ticket JWT Auth - habib-asgharzade)

Language: [فارسی](./result.fa.md) | English

Author: @habib-asgharzade
Link: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/7

Summary:
- Implements JWT issuance with role and scope claims and basic endpoint protection.
- Ticket and screening endpoints manually check scope claims, but Admin role is not enforced for screening creation.
- Screening creation route is `/api/screenings/screenings`, not `/api/screenings`.
- No tests or solution-level README are included; repo contains `.vs` and build artifacts.
- Sensitive values (JWT key and SQL password) are committed in config.

Score Breakdown:
| Criteria | Weight | Score (0-100) | Weighted | Notes |
| --- | ---:| ---:| ---:| --- |
| Correctness (role + scope enforced) | 35% | 60 | 21.00 | Scope checks exist, but Admin role check and route contract are off. |
| Security Best Practices | 25% | 45 | 11.25 | BCrypt used, but secrets and DB password are committed. |
| Code Quality & Readability | 20% | 55 | 11.00 | Services/controllers are straightforward but policies are inconsistent. |
| Tests / Negative Scenarios | 10% | 10 | 1.00 | No tests provided. |
| Documentation | 5% | 10 | 0.50 | No README in the solution folder. |
| Submission Speed | 5% | 0 | 0.00 | Not eligible (core spec deviations). |
| **Total** | **100%** |  | **44.75** |  |

Strengths:
- JWT includes `sub`, `role`, `scope`, and `iat`, with issuer/audience validation.
- Basic scope checks are implemented for tickets and screenings.
- Adds rate limiting and health checks.

Areas to Improve:
- Enforce Admin role for screening creation and align the endpoint path to `/api/screenings`.
- Move secrets (JWT key, DB password) out of committed config.
- Add tests and remove `.vs`/`bin`/`obj` artifacts.
