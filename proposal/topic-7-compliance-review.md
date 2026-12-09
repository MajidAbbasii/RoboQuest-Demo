# RoboQuest — GRAIL Genesis Topic 7 Compliance Review

**Review date:** 2026-12-08  
**Proposal reviewed:** `proposal-draft.md` v1.1 and supporting design documents available on 2026-12-08  
**Purpose:** Clause-by-clause gap analysis against the published Open Call Terms and Conditions, Annex 1 Topic 7, general data requirements, and evaluation criteria.  
**Status:** Review completed; multi-task direction and the three-task/one-arm portfolio have been confirmed by the applicant; proposal is not yet submission-ready.

## 1. Executive finding

The v1.1 narrative and supporting design documents cover the central Plan–Fail–Repair data loop: human-authored or confirmed atomic-action plans, execution traces, explicit failure diagnosis, natural-language explanations, recovery actions, revised plans, outcome evaluation, game feedback, and structured export. They define three task families, task-specific failure-and-repair cycles and acceptance tests, two gameplay modes, a bounded environment-variation matrix, a shared architecture with a reusable action-card contract, a proposed dataset/episode schema, a formative evaluation workflow, screen-level UI/UX behaviour and mission/tutorial progression. The proposal also explains downstream dataset utility; adds a staged adoption pathway and cautious EU/environmental/educational impact rationale; and decomposes delivery into six work packages with dependencies, four stage gates, task-level acceptance evidence, KPI measurement definitions, role requirements and critical-path controls. These remain planning baselines, not evidence of completed implementation or committed resources.

The main remaining breadth limitation is **robot-embodiment variation**. Topic 7 expects variation across tasks, environments and robot embodiments, from simple atomic-action sequences to longer-horizon tasks involving tools and failures. The applicant has confirmed three task families (pick-and-place, sorting, stacking/ordered placement), one simulated arm, guided/tutorial and challenge/recovery modes, and a bounded environment-variation matrix. Stacking provides a bounded longer-horizon task through multi-step ordering and support dependencies. The funded scope does not include a second robot embodiment; this residual gap must be stated honestly and managed through a modular robot interface and a future-extension pathway. The proposed task and gameplay breadth is now defined, but still requires technical implementation and user validation.

The second major weakness is **Impact and Implementation evidence**. The v1.1 draft articulates plausible user groups, downstream dataset uses, a staged adoption route and cautious EU/environmental/educational value. These are still prospective: there is no validated user demand, external adopter, market evidence, independent reuse or quantified sustainability result. Concrete team/resource allocation also remains open. The applicant-skills subsection remains intentionally blank as instructed; this must remain blank in the draft until the applicant supplies the content, but the live application must still contain truthful evidence of implementation capacity.

## 2. Topic 7 requirement-by-requirement matrix

| Official requirement | Evidence in v1.1 | Status | Required action |
|---|---|---|---|
| Gamified simulator eliciting Plan–Fail–Repair data from human users in simulated robot tasks | Sections 1, 3, 3.1, 3.1.1 and 7 describe the game-like Unity simulation and complete interaction loop. | Covered | Validate usability with test users and retain evidence. |
| Users solve, inspect, explain and repair simulated robot tasks | Sections 3.1 and 7 include plan creation/confirmation, observation, diagnosis, explanation, repair and retry. | Covered | Ensure the actual interface makes each step explicit and logged. |
| Different gameplay modes | Section 3.1.1 and `task-specifications.md` define guided/tutorial and challenge/recovery modes with different assistance levels and logging. | Covered in design; validation pending | Implement both modes and validate usability, hint logging and scoring with test users. |
| Usable interaction and tutorial flow | `ui-ux-specification.md` and `mission-and-tutorial-design.md` define screen flow, task-specific repair controls, progressive hints, replay and accessibility requirements. | Covered in design; implementation/usability validation pending | Implement and test the interaction flows; do not present planned UX or learning outcomes as validated. |
| Variable tasks | Applicant-confirmed pick-and-place, sorting, and stacking/ordered placement each have an objective, scripted failure, diagnosis/repair flow, task-specific success conditions and acceptance tests in section 3.2.1 and `task-specifications.md`. | Covered in design; technical validation pending | Implement all three task families and verify each acceptance test; do not present design specifications as implemented functionality. |
| Variable environments | Section 3.2.2 and `task-specifications.md` define controlled variation across workspace layouts, object poses, target/bin/stack layouts and optional obstacles. | Covered in design; exact ranges/implementation pending | Validate parameter ranges against the selected arm after import and calibration; implement and test the core variations. Keep obstacles optional until collision validation is reliable. |
| Variable robot embodiments | Applicant has confirmed one simulated robotic-arm embodiment for the three core tasks. | Residual gap / managed scope | Do not claim multiple embodiments. Provide a modular robot interface and document a second embodiment as a future extension unless feasibility, budget and acceptance criteria support adding one. |
| Simple atomic-action sequences and parametrizable actions | Sections 3.1, 4, 5.1 and 6 plus `technical-architecture.md` define a shared action-card contract, required logical fields, common manipulation cards, sorting/stacking-specific cards, preconditions, expected effects, validation reasons and plan provenance. | Covered in design; implementation pending | Freeze concrete C# types and numeric parameter ranges after selecting the Unity/arm configuration; implement validation and executable tests. |
| Longer-horizon tasks involving tools and failures | Stacking/ordered placement adds multi-step dependencies and a scripted precedence/support-constraint failure; tool use is deferred. | Partial / bounded | Implement and validate the stacking task as the bounded longer-horizon case. Tool use remains a stretch objective and is not a core dependency. |
| Capture human plans as atomic-action sequences | Sections 3.1, 5.1 and 6. | Covered | Ensure both initial and revised plans are exported, not merely the final plan. |
| Capture reasoning/explanations, including natural language | Sections 3.1, 5.1 and 5.2. | Covered | Define annotation prompts, language policy, minimum useful explanation criteria and quality review. |
| Capture failure identification and diagnosis | Sections 3.1, 3.2 and 5.1. | Covered | Include the observable evidence and timestamp linked to the diagnosis. |
| Capture recovery actions and revised plans | Sections 3.1 and 5.1. | Covered | Keep the user's repair action distinct from the robot's autonomous replanning/execution in the schema. |
| Player feedback based on task success, safety, speed and retries | Sections 3.1.1, 4 and 9 and the dataset rubric define independent human-contribution, robot/task and data-quality results; time/retries are descriptive context. | Covered in design; calibration pending | Define operational thresholds and test the formative rubric; speed must not override safety, task validity or annotation quality. |
| Structured machine-readable episode export | Section 5.1 and `dataset-specification.md` define a versioned episode envelope, ordered event stream, task-specific fields, outcome semantics, reason codes, package layout and validation gates; JSONL, JSON and CSV exports are proposed. | Covered in design; implementation pending | Freeze machine-readable schemas and data dictionary, add example exports and validate interoperability against prototype episodes. |
| Limited demonstration dataset generated with the tool | Sections 5.1, 8 and D4 specify generated episodes. | Covered, but target needs calibration | Annex 1 requires a limited demonstration dataset and expressly says a large-scale dataset is not required. The draft's 200 complete PFR episodes are a voluntary KPI, not a call minimum. Retain only if a measured throughput/user-recruitment plan supports it; otherwise reduce or stage the target. |
| Software modules implementing the data-generation environment | D2 and section 8 include a runnable Unity capture tool. | Covered | Map software modules to acceptance tests and named owners. |
| Data-model and export-pipeline documentation | Sections 5.1–5.2 and D4/D6. | Covered | Ensure the final package includes schema, field definitions, event ordering, versioning and example exports. |
| Game manual and technical documentation | D2, D6 and work plan. | Covered | Keep user-facing game manual distinct from developer/technical documentation. |
| Software validation with test users and demonstration dataset | Sections 8, D4 and D5. | Covered in plan | Add a credible test-user recruitment, consent, session count and usability/annotation-quality protocol. |
| Legal compliance documentation: anonymisation, consent, metadata, provenance, licensing, privacy and copyright | Sections 5.1, 10, 12 and D6. | Covered in principle; implementation details open | Prepare actual consent/notice and data-handling procedure; audit all assets, libraries and generated content. |
| Written warranty for every deliverable set | D7 and sections 12–13 explicitly provide for a written warranty. | Covered | The warranty must cover legality of collection, provision and intended use under all applicable law, not merely GDPR or licensing. Attach it to each applicable deliverable set as required by Annex 1. |
| Data description: volume, formats, access patterns and technical requirements | Section 5.1 includes all four, including simulation clocks, coordinate frames, seeds, metadata and access tiers. | Covered | Measure the stated 20–100 MB estimate and confirm the access tier with GRAIL during IMP. |

## 3. General call compliance

| Requirement | Current position | Status / action |
|---|---|---|
| One legal entity; no consortium | Draft identifies one applicant legal entity but leaves its details open. | Applicant must confirm legal identity and that the application is not submitted as a consortium. |
| Eligible country, ownership/control and security conditions | Open questions mention country and ownership/control, but the project text does not yet operationalise the restrictions. | Confirm establishment and control eligibility; ensure all project and subcontracted activities occur in eligible countries; address Europe-first data sovereignty and any required Ownership Control Declaration. |
| No conflict with GRAIL partners/affiliates and their employees/associates | Open questions mention links to GRAIL partners. | Perform and document the conflict-of-interest check before submission. |
| No prohibited data | Draft excludes Article 9 special-category data, health, physiological and biometric-identification data. | Keep these exclusions in the actual collection pipeline, test protocol and data-release checklist. |
| GDPR, privacy, copyright, consent, provenance and licensing | Addressed at policy level in sections 5, 10 and 12. | Finalise operational documents and third-party rights audit. |
| Europe-first data sovereignty | Secure transfer is mentioned, but residency/location and access-control commitments are not explicit. | Define hosting/storage region, transfer route, access controls and subcontractor locations consistently with the call. |
| Open-source / ecosystem contribution where feasible | Draft proposes reusable public synthetic data and open documentation subject to rights and agreement. | Add a conditional pathway for registering reusable outputs on GRAIL/AI-on-Demand platforms where available and agreed; do not assume platform/API access. |
| TRL expectation | Initial TRL evidence is open; Terms say projects are expected to start at TRL 2 and finish at TRL 4, but this is not mandatory. | Assess the actual starting maturity and provide truthful evidence; do not claim TRL 2 or 4 without support. |
| Three-stage, eight-month programme | Work plan maps 1 + 4 + 3 months. | Covered; convert outputs into measurable stage acceptance criteria and dependencies. |
| Budget, lump sum, payment and retention | Budget is TBD; cash-flow section recognises no advance and retained payments. | Cost the work packages, verify eligible costs and use the exact signed agreement for final cash-flow assumptions. |
| Gender Equality Plan, if applicable | Not addressed because applicant type is unknown. | Check whether applicant is a public body, university or research organisation in an EU/Associated country; if so, confirm the required GEP. |
| Online FundingBox form, English, mandatory fields and deadline | Draft correctly notes that it is not itself the submission form. | Transfer only requested content into the live form; verify current field limits and attachments. Deadline: 10 February 2027, 17:00 Brussels time. |

## 4. Evaluation-criteria assessment

The Terms and Conditions evaluate Excellence, Impact and Implementation, each on a 0–5 scale. Each individual criterion has a threshold of 3 and the overall threshold is 10. If pre-scoring is triggered, Relevance is weighted 15%, Impact 35%, and Implementation 50%. The Topic 7 tie-breaker includes the number of validated, structured planning, failure-diagnosis and recovery traces.

### Excellence — partly strong, still needs evidence

- **Strengths:** clear problem statement; direct Topic 7 interaction loop; structured annotations; transparent baseline planner; cautious related-work comparison; explicit legal/data-governance intent.
- **Weaknesses:** the confirmed three-task scope improves task breadth, but only one robot embodiment is included; gameplay/environment variation and technical feasibility still need validation; the proposed downstream data uses have not yet been tested with independent researchers or developers.
- **Action:** validate the dataset's usefulness for planning, diagnosis and recovery analysis with representative users; report annotation quality, task coverage and simulator limitations before making claims about model-training value.

### Impact — material gap

- **Strengths:** reusable schema, public synthetic-data intention, benchmark scenarios, episode-level access and related-work positioning.
- **Weaknesses:** the adoption pathway remains prospective; no external adopter, customer, partner, independent reproduction, quantified environmental benefit or market validation is confirmed. One robot embodiment remains a deliberate scope limitation.
- **Action:** validate the stated user needs and adoption assumptions through test-user/independent-user feedback where feasible. Report only evidenced uptake, reuse and environmental effects; do not convert the proposed pathway into a claim of market traction or multi-embodiment scalability.

### Implementation — material gap

- **Strengths:** 1+4+3-month work plan; six linked work packages; four stage gates; task-level acceptance matrix; KPI measurement definitions; critical path and scope controls; deliverable list, risks and cost-based budget framework.
- **Weaknesses:** team skills intentionally blank; no named owners or availability; Unity/robotics/data/test-user resources unconfirmed; technical feasibility unproven; budget and cash-flow values TBD.
- **Action:** preserve the blank applicant-skills subsection in the draft as requested, but before submission the applicant must provide truthful team/role/capacity evidence in the appropriate application fields. Complete role ownership, resource-allocation and cost fields using applicant-confirmed information; validate stage gates against the live FundingBox form and binding agreement.

## 5. Confirmed scope decisions and remaining implementation gates

The applicant has confirmed the core scope. The remaining work is to validate the design and freeze measurable implementation details:

1. **Gameplay modes:** guided/tutorial and challenge/recovery are defined; implement, usability-test and document their different assistance levels.
2. **Task breadth:** the three-task portfolio is confirmed and task-specific specifications/acceptance tests are recorded in `task-specifications.md`; implement and validate each one.
3. **Embodiment breadth:** one robotic-arm embodiment is confirmed. Do not claim multiple embodiments; retain a modular interface and document a second embodiment as future work.
4. **Environment breadth:** the bounded variation matrix is defined in section 3.2.2 and `task-specifications.md`; fix numeric parameter ranges after selecting and validating the arm model.
5. **Longer-horizon/tool use:** stacking is the bounded multi-step task. Tool use and obstacle-based recovery are stretch objectives only.
6. **Episode target:** the limited demonstration dataset is required; retain the voluntary 200-episode target only if measured throughput and the test-user plan support it.
7. **Shared architecture:** `technical-architecture.md` defines the common episode lifecycle, logical records, action-card contract, task adapters, validation, event capture and architecture-level acceptance checks. Convert these into executable tests after selecting the Unity/arm configuration.
8. **Dataset design:** `dataset-specification.md` defines the episode/event contract, task-specific fields, outcome labels, privacy controls, package layout and validation gates. Freeze the concrete JSON schemas and test example exports against real episodes during Stage 1.
9. **Impact and adoption:** proposal section 4.3 maps dataset fields to downstream planning, diagnosis, recovery and benchmark use; section 4.4 defines intended user groups, a staged adoption pathway and cautious EU/environmental/educational value claims. These remain hypotheses until user feedback, independent reproduction or actual reuse is evidenced.
10. **Work packages and acceptance:** `work-packages-and-acceptance.md` defines WP1–WP6, dependencies, G1–G4 stage gates, task-level evidence, KPI measurement, role requirements and critical-path scope controls. It is a planning baseline; named owners, resource allocations, prices and availability remain unconfirmed.

### Confirmed bounded multi-task portfolio

The applicant has approved one robotic-arm embodiment and three distinct task families. Use a shared action vocabulary where possible, while defining task-specific goals, constraints and acceptance tests:

| Task family | Core objective | Example Plan–Fail–Repair case | Why it is distinct |
|---|---|---|---|
| 1. Pick and place | Move one object from a start region to a target region. | Unreachable pick pose; user diagnoses and relocates the object; robot replans. | Baseline transport task; validates reachability and grasp/transfer/release. |
| 2. Sorting | Use a configured object attribute (initially a colour label in scenario metadata, not computer vision) and place the object in the matching bin. | Deliberately incorrect destination assignment; user identifies the mismatch and revises the destination/action sequence. | Adds goal selection and object-to-destination mapping, not just changed coordinates. |
| 3. Stacking / ordered placement | Place three blocks in a specified order/support arrangement. | Invalid precedence or support dependency; user diagnoses the violated relation and revises the sequence. | Adds multi-step dependencies and longer-horizon sequencing. |

Use a guided/tutorial mode for learning the action cards and a challenge/recovery mode for less guided Plan–Fail–Repair sessions. Treat tool use (for example, manipulating a simple fixture or using a pusher) as a stretch objective only after the three core task families are feasible; do not make it a critical dependency. Environment variation can be applied across the three tasks through target/bin layout, object positions, workspace boundaries and optional simple obstacles, with collision-based scoring enabled only where validated.

The portfolio and one-arm constraint are applicant-confirmed scope decisions, not claims of existing implementation. Each task still needs its own task specification, parameter ranges, success criteria, at least one reproducible failure-and-repair case, data-schema mapping and acceptance test before development is treated as complete. The proposal must distinguish the first pick-and-place demonstrator from the two additional funded task families.

The recommended approach is to keep the planned first demonstrator narrow while making the funded architecture demonstrably extensible. The application should not claim support for multiple tasks or embodiments unless a concrete implementation and acceptance test are included in the work plan and budget.

## 6. Submission blockers / pre-submission gates

- Resolve the Topic 7 breadth gap or explicitly document and accept the residual risk.
- Confirm the legal applicant, eligible country, ownership/control, conflicts of interest and any applicable GEP.
- Complete a credible team/resource allocation and technical feasibility plan. The applicant-skills paragraph in the proposal remains blank until the applicant provides it.
- Establish baseline evidence and realistic KPIs; validate the episode target and user-testing throughput.
- Implement and usability-test the documented UI/UX and tutorial progression; confirm the first-time user can complete the Plan–Fail–Repair flow without bypassing validation.
- Finalise data schema, measured size, access tier, storage/transfer sovereignty, consent, privacy and licensing.
- Cost the work packages and verify working capital under the binding milestone/retention terms.
- Verify all live FundingBox fields, mandatory declarations and requested uploads; submit in English by the official deadline.

## 7. Official sources used

1. GRAIL Genesis Open Call Terms and Conditions, especially sections 1–3 and Annex 1, Topic 7 (pp. 3–10, 13–15, 18–20, 23–24, 40–42): https://ats-public-files-production.s3.eu-central-1.amazonaws.com/round/6a6b1af08d7e7a73486c66f6/27573009-f49b-4cb3-97a6-6177a9a383f8-GRAIL_Open_Call_Terms_and_Conditions.pdf
2. GRAIL Open Calls Technical Guidelines: https://ats-public-files-production.s3.eu-central-1.amazonaws.com/round/6a6b1af08d7e7a73486c66f6/51f29665-dacc-44ee-a73b-375ae63cad93-GRAIL_Genesis_Open_Call_Technical_Guidelines_Document.pdf
3. Official Genesis call page and application instructions: https://grail-robotics.ai/open-call/genesis/

The Terms and Conditions and Annex 1 are binding over summaries or secondary call listings. The FundingBox form remains a live, account-accessible application interface and its exact field limits/attachments must be checked directly before submission.
