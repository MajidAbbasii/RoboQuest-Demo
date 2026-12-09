# RoboQuest — Work Packages, Schedule and Acceptance Matrix

**Document status:** Proposed delivery baseline v0.1  
**Project duration:** 8 months, aligned to the call's 1 + 4 + 3 month stages  
**Scope:** One simulated robotic-arm embodiment; pick-and-place, sorting and stacking/ordered placement; guided/tutorial and challenge/recovery modes.

This document translates the proposal's work plan into bounded work packages, dependencies, outputs and evidence. It is a planning baseline, not evidence that the work has been performed or that resources are already committed. Named owners, resource allocations, rates and supplier commitments must be added only after the applicant confirms them.

## 1. Delivery principles

1. Implement the shared episode lifecycle and data contract once; add task-specific definitions, validators and evaluators without duplicating the core workflow.
2. Validate pick-and-place first as the technical vertical slice, then extend the same arm and action-card contract to sorting and stacking.
3. Keep scripted failures deterministic and observable. Do not make obstacle/collision recovery, unstable-grasp simulation, tool use, learned planning or a second robot embodiment critical-path dependencies.
4. Treat the Unity tool, dataset and benchmark package as separate but linked deliverable streams, each with explicit acceptance evidence.
5. Freeze numerical thresholds only after selecting the robot model and measuring the simulator in Stage 1. Do not invent tolerances in the application narrative.

## 2. Work packages

| WP | Timing | Purpose and main activities | Outputs | Dependencies |
|---|---|---|---|---|
| WP1 — Requirements, architecture and validation baseline | M1 | Confirm Topic 7 requirements and mentoring-plan scope; pin the exact Unity 6.6 Supported-release editor patch; verify the selected xArm 6 description/import workflow and choose the physics approach after the compatibility smoke test; freeze logical architecture, task definitions, schema version 1 draft, data governance, KPI definitions, risk register and test protocol. | Requirements baseline; approved architecture; verified robot/scene profile decision; dataset schema baseline; risk and validation plan; Individual Mentoring Plan inputs. | Project start and mentor decisions/access where applicable. |
| WP2 — Shared simulation and episode vertical slice | M2–M3 | Build the Unity scene and single-arm adapter; implement common action cards, plan validation, episode orchestration, event logging and local export; implement pick-and-place baseline and unreachable-pick failure/repair/retry. | Runnable pick-and-place vertical slice; common action-card contract; first schema-valid episode exports; automated smoke and lifecycle tests. | WP1 decisions; selected robot profile and physics configuration. |
| WP3 — Multi-task scenarios and game modes | M3–M4 | Extend shared workflow to sorting and stacking; implement task-specific failure evidence, diagnosis/repair fields and success evaluators; add guided/tutorial and challenge/recovery modes; implement bounded scene/layout variations; pilot formative evaluation and feedback. | Three task-family scenario packages; one scripted failure/recovery case per task; two gameplay modes; task-specific acceptance tests; provisional evaluation rubric and game manual draft. | WP2 shared lifecycle and export contract. |
| WP4 — Data acquisition, curation and quality assurance | M4–M5 | Run repeatability tests; generate and curate demonstration episodes; validate schema, event ordering, provenance, privacy screening and outcome labels; pilot rubric consistency and reviewer guidance; measure actual episode sizes and generation throughput; conduct planned test-user sessions if recruitment and consent are available. | Versioned demonstration dataset; data dictionary; validation/quality report; evaluation/rubric-pilot report; measured volume and throughput; user-feedback summary where sessions occur. | Stable WP2/WP3 build; approved consent/privacy process before user testing. |
| WP5 — Benchmarking, interoperability and final integration | M6–M7 | Package reproducible benchmark scenarios; test batch and episode-level data access; verify replay instructions and portable exports; perform independent technical review where feasible; fix high-priority defects; prepare agreed GRAIL handoff format without assuming unavailable APIs. | Benchmark package and results; interoperability/replay report; release candidate; defect and limitation register. | WP3/WP4 outputs; confirmed handoff requirements. |
| WP6 — Documentation, rights, warranty and handover | M7–M8 | Finalise user/developer documentation, installation and reproduction guides, source/asset bill of materials, provenance/licensing/privacy records, warranty evidence and final packaging. | Final tool/source package; final dataset and metadata; manuals; rights and privacy package; written warranty package; final handover report. | WP5 release candidate; verified asset rights and applicable agreement terms. |

## 3. Stage gates and acceptance evidence

| Stage gate | Timing | Minimum acceptance evidence | Decision if not met |
|---|---|---|---|
| G1 — Design baseline approved | End M1 | Requirements-to-deliverable traceability; pinned Unity patch; completed xArm/importer compatibility smoke test and selected physics configuration; architecture and schema baseline; defined task constraints and provisional KPI measurement protocol; risk and data-governance plan. | Re-scope technically unverified features; do not begin dependent implementation until the robot/simulation baseline is verified. |
| G2 — Core vertical slice works | End M3 | Pick-and-place baseline completes; scripted unreachable-pick case is detected with evidence; human diagnosis/explanation and repair are recorded; robot validates and retries; export passes initial schema/lifecycle tests. | Prioritise core lifecycle, deterministic failure and data integrity; defer non-essential UI polish and optional variations. |
| G3 — Three-task capture tool and dataset ready | End M5 | All three tasks have a baseline, at least one reproducible failure-and-repair case and task-specific success checks; both gameplay modes work; demonstration dataset and data dictionary exist; automated validation report and measured dataset size are available. | Reduce scenario variations before reducing the three confirmed task families; record any unmet acceptance criterion and obtain agreement on corrective action. |
| G4 — Final package accepted | End M8 | Final tool and documentation; replayable benchmark package; validated dataset and provenance; KPI and limitations report; rights/privacy review; written warranty and handover evidence. | Resolve critical defects and missing legal/data artefacts before final handover; report any remaining limitation transparently. |

## 4. Task-level acceptance minimums

| Task | Required baseline | Scripted failure and recovery | Evidence required |
|---|---|---|---|
| Pick-and-place | Reachable box is grasped, lifted, transferred and released inside target. | Unreachable pick pose is rejected with a reason; human relocates/revises pose; robot revalidates and retries. | Task evaluator results; pose/frame and reachability evidence; original/revised plan; ordered events; final outcome. |
| Sorting | Configured objects are placed in bins matching their configured attributes. | Wrong object-to-bin mapping is detected before release; human corrects assignment; robot retries affected transfer. | Object/attribute/expected and selected bin IDs; mismatch reason; mapping revisions; per-object final result. |
| Stacking / ordered placement | Three blocks satisfy the specified order/support arrangement and placement checks. | Invalid precedence/support dependency is detected before unsafe release; human revises order/dependency; robot retries. | Required and actual order; support relations; violated rule; placement/stability evidence; final outcome. |

Each task also requires a baseline-only run, a complete failure-and-repair run, a failed or invalid correction case where safely testable, and repeated execution under a fixed build/configuration/seed. The number of repetitions and the numerical stability/tolerance thresholds are fixed after Stage 1 feasibility measurements.

## 5. KPI ownership and measurement

| KPI | Proposed measurement | Work package / evidence |
|---|---|---|
| Task-family coverage | Count of task families passing their complete acceptance suite; target 3/3. | WP3 task test reports. |
| Scripted failure repeatability | Correct intended failure label divided by repeated eligible scripted-failure runs under the same configuration; proposed target at least 90%. | WP4 repeatability report; denominator, seeds and exclusions disclosed. |
| Export quality | Eligible exported episodes passing agreed schema and completeness checks; proposed target at least 95%. | WP4 validator report; invalid/incomplete records reported separately. |
| Recovery performance | Recovery successes divided by eligible recovery attempts, reported separately by task and failure type. | WP4/WP5 benchmark tables; no universal target until baseline data exist. |
| Dataset delivery | Versioned episode/event files, schema, data dictionary, provenance, access/licence description and validation report delivered. | WP4/WP6 release checklist. |
| Reproducibility | Independent or documented repeat run reconstructs selected scenarios and expected outcomes using the supplied build/configuration/seed. | WP5 replay and benchmark report. |
| User feedback | Number and profile of consented test sessions, completion/assistance observations and structured feedback, if recruited. | WP4 usability summary; no assumed participant count before recruitment plan. |
| Evaluation protocol readiness | Versioned rubric, reviewer guidance, component-level records, assistance context and documented pilot/reviewer-agreement results. | WP3/WP4 evaluation report; scores remain formative until calibrated. |

The 200-complete-episode figure remains a voluntary planning target only. WP4 must measure throughput and annotation completeness before confirming a numeric dataset target. A limited, validated demonstration dataset is the committed concept; unsuccessful and incomplete episodes are retained with explicit outcome labels according to the data specification.

## 6. Roles and resource planning — intentionally unassigned

| Capability / role | Main responsibility | Required availability evidence | Assigned person/provider |
|---|---|---|---|
| Project and delivery lead | Scope, schedule, budget, risk, reporting and acceptance coordination. | Confirmed availability across M1–M8. | TBD by applicant. |
| Unity simulation developer | Scene, interaction UI, robot adapter, physics and build/release. | Demonstrable Unity capability and confirmed availability for WP2–WP6. | TBD by applicant. |
| Robotics/planning specialist | Arm profile, kinematics/reachability, action constraints and task validation. | Technical competence and availability for WP1–WP5. | TBD by applicant or eligible subcontractor. |
| Data engineer / QA | Episode/event schema, export, validation, provenance, benchmark and quality reports. | Data-format/testing capability and confirmed availability for WP1–WP6. | TBD by applicant or eligible subcontractor. |
| User-testing support | Test protocol, consent, session facilitation and feedback analysis. | Recruitment route, consent process and available support for WP4. | TBD by applicant or eligible subcontractor. |

One person may cover more than one role only where the applicant can demonstrate the necessary skills and realistic time capacity. The proposal's applicant-skills subsection remains blank until the applicant supplies wording. No unconfirmed contributor or subcontractor is represented as committed.

## 7. Critical path and scope controls

**Critical path:** WP1 robot/simulation selection → WP2 pick-and-place vertical slice and shared data lifecycle → WP3 sorting/stacking and gameplay modes → WP4 curated dataset and quality evidence → WP5 benchmark/replay validation → WP6 warranty and handover.

If schedule pressure occurs, defer optional obstacles, collision-based scoring not validated by the chosen geometry, unstable-grasp physics, tool use, a second robot embodiment, external AI/LLM planning, video capture and unconfirmed GRAIL API integration. Do not silently remove the three confirmed task families, the human diagnosis/explanation/repair loop, dataset provenance or required written warranty; any material scope change must be agreed and reflected in the acceptance matrix.

## 8. Budget mapping still required

The costed budget must map the applicant's confirmed resource allocations and eligible rates, software/computing, test-user activity, data storage, specialist subcontracting, documentation and delivery requirements to WP1–WP6 and the three call stages. Each cost must be supported by a defensible calculation or quote. No amounts, rates, cash contributions or subcontractor costs are invented in this baseline. The applicant must also demonstrate working capital for delivery before milestone payments and retained amounts are released.

## 9. Open decisions before submission

- Complete resource allocations against actual named-owner availability; preserve the applicant-skills subsection as blank until applicant wording is supplied.
- Pin the exact Unity 6.6 Supported-release editor patch; smoke-test the selected xArm 6 description/importer combination; then confirm physics settings and supported validation methods. The design baseline is selected and Editor files are present, but the installation is incomplete and technical compatibility remains unverified.
- Freeze numeric IK/reachability, joint/workspace, placement and stacking-stability thresholds from measured tests.
- Confirm test-user recruitment, consent, sample plan and whether independent reproduction can be arranged.
- Cost WP1–WP6 and stress-test cash flow against the binding Sub-Grant Agreement.
- Verify exact FundingBox fields, stage deliverable wording, warranty terms and any mentor-approved changes before submission.

