# RoboQuest — Final Proposal Consistency Review

**Review date:** 2026-12-08  
**Materials reviewed:** Main narrative v1.1 and the current task, architecture, dataset, governance, evaluation, UI/UX, mission/tutorial, work-package and Topic 7 compliance documents.  
**Result:** Internal design consistency is substantially aligned after the corrections recorded below. The proposal is **not submission-ready** because technical, applicant, budget, legal and live-form evidence remains outstanding.

## 1. Executive conclusion

The proposal now presents one coherent product: a self-contained Unity simulation using one UFACTORY xArm 6 embodiment to capture human-supervised Plan–Execute–Fail–Diagnose–Repair–Validate episodes across pick-and-place, sorting and stacking/ordered placement. The shared ActionCard, orchestrator, validator, robot adapter, task evaluators and event recorder provide a consistent lifecycle. The dataset, evaluation model, UI/UX and tutorial content describe the same interaction and authority boundaries.

No remaining contradiction was identified in the core scope or episode lifecycle during this document-level review. This is a consistency review of the current project documents, not a technical feasibility certification, legal opinion, guarantee of call eligibility, or approval of the live FundingBox application.

## 2. Cross-document consistency matrix

| Area | Agreed baseline | Cross-document result | Remaining qualification |
|---|---|---|---|
| Task portfolio | Pick-and-place, sorting, stacking/ordered placement | Aligned across narrative, task specifications, architecture, dataset, tutorials and WPs | All three remain unimplemented and technically unvalidated. |
| Robot embodiment | One simulated UFACTORY xArm 6 with standard parallel gripper | Aligned; no claim of multiple robot embodiments | Exact Unity/importer compatibility, Xacro expansion, gripper/TCP behaviour and file-level asset rights remain unverified. |
| Planning and execution | Human creates/confirms high-level ActionCards; robot executes accepted actions autonomously | Aligned across narrative, architecture and UI | Exact C# DTOs and motion execution are not implemented. |
| Scripted failures | Unreachable pick pose; wrong sorting destination; invalid stacking dependency | Aligned after wording corrections | Reachability, pre-release mismatch and dependency gates must be tested in the actual simulator. |
| Repair lifecycle | Human diagnosis/explanation and task-level correction; immutable new plan revision; revalidation before retry | Aligned across architecture, dataset, UI and mission scripts | Runtime state machine and event linkage remain unimplemented. |
| Gameplay modes | Guided/tutorial and Challenge/recovery, with identical task and safety rules | Aligned across narrative, UI, tutorial and evaluation | Hint tracking, accessibility and usability require user testing. |
| Evaluation | Human contribution, robot/task execution and dataset quality are separate; time/retries are descriptive | Aligned across narrative and dataset rubric | Human rubric remains formative until reviewer calibration and pilot testing. |
| Data product | Episode summary plus ordered event stream; JSONL records, JSON metadata/schema, CSV benchmark aggregates | Aligned across narrative, architecture and dataset specification | Machine-readable schemas are proposed, not frozen or implemented; no actual episode dataset exists yet. |
| Privacy and rights | Minimise participant data; separate consent/contact records; audit assets; gate public release by rights and consent | Aligned across narrative, dataset and governance plan | Controller, processors, regions, retention, participant notice, licence choices and xArm file-level rights remain open. |
| UX and tutorial | Shared 3D workspace, ActionCards, evidence-based failure/repair, Learn → Diagnose and Recover → Adapt | Aligned across UI, tutorial and narrative | No UI or tutorial has been implemented or tested. |
| Delivery plan | Eight months, three stages (1+4+3), six WPs, four stage gates, D1–D7 | Aligned at planning level | Named owners, capacity, cost, cash flow and actual stage acceptance terms remain to be confirmed. |

## 3. Corrections made during this review

1. Replaced the ambiguous sorting failure description with a deterministic wrong object-to-bin assignment checked against configured scenario metadata before release; explicitly stated that the initial colour attribute is not a computer-vision requirement.
2. Aligned the narrative's action vocabulary to `transfer` rather than the informal `move` label.
3. Aligned the first demonstrator's repair UX with the UI accessibility rule: bounded scene manipulation is supported, but dragging is not the only essential input; retry is gated by accepted revalidation.
4. Updated the feedback description to match the four-component formative human rubric and the separate robot/task and data-quality results. Time and retries are descriptive context, not primary penalties.
5. Clarified that human-authored explanations are not automatically public or synthetic; their release depends on participant notice/consent, rights and the agreed access tier.
6. Updated WP1/G1 to reflect that Unity 6.6, xArm 6 and the URDF importer are selected design baselines, while Editor installation and compatibility/physics validation remain Stage 1 work.
7. Updated the compliance review and open-questions summary to include the UI/UX and mission/tutorial documents and their implementation/usability gates.

## 4. Remaining submission blockers

These are not drafting gaps that can be responsibly filled by assumption. They require applicant evidence, technical tests, official application data or legal/contractual decisions.

### A. Applicant and eligibility

- Confirm the legal applicant entity, legal form, establishment country, ownership/control and security eligibility under the call.
- Confirm there is one applicant entity, no prohibited conflict with GRAIL partners/affiliates, and whether a Gender Equality Plan applies to the applicant type.
- Keep the applicant-skills subsection blank in this draft until the applicant supplies the wording, as explicitly requested. The live application must nevertheless provide truthful implementation-capacity evidence in the required fields.
- Name actual role owners or eligible subcontractors and confirm their competence, availability, location and status. Do not describe unconfirmed support as committed.

### B. Technical feasibility and demonstrator

- Repair/complete the pinned Unity 6.6 editor installation and run the xArm 6 / gripper / URDF-Importer compatibility smoke test; note that 6.6 is a Supported release, not LTS.
- Expand the Xacro, resolve meshes and dependencies, verify articulation hierarchy, joint axes/limits, coordinate frames, scale, gripper mimic-joint behaviour and TCP.
- Verify file-level licences and redistribution rights for every robot/gripper mesh and dependency; repository-level licensing alone is not sufficient evidence for separately supplied assets.
- Calibrate Unity physics, IK/reachability, grasp, placement, sorting-bin entry and stacking support/stability. Preserve a deterministic unreachable-pick case.
- Implement and test the pick-and-place vertical slice before relying on the three-task funded scope; sorting and stacking must each pass their own acceptance tests.
- Establish the actual starting TRL and retain evidence. Do not claim a TRL level without supporting artefacts.

### C. Data, evaluation and user testing

- Freeze and implement the JSON schemas, reason-code registry, data dictionary and cross-record validator; test them against real prototype episodes.
- Measure episode size and throughput before confirming the voluntary 200-complete-episode target or 20–100 MB estimate. The limited demonstration dataset is the committed concept; those figures are conditional planning assumptions.
- Confirm recruitment route, evaluation language(s), participant notice/consent, retention and withdrawal rules, reviewer protocol and rubric-pilot approach before any human research collection.
- Implement privacy screening and complete manual free-text review before any release. Human annotations must not be made public merely because the simulator state is synthetic.
- Confirm GRAIL access tier and transfer route during the mentoring process; do not assume platform/API access.

### D. Budget and delivery capacity

- Allocate real owners and capacity to WP1–WP6 and D1–D7.
- Build the budget from applicant-confirmed rates, quotes and eligible costs; map each cost to a WP, stage and accepted output.
- Verify cash flow against the binding payment and retention clauses; do not assume advance funding.
- Confirm any subcontractor eligibility, location, scope, cost and availability.

### E. Application submission

- Read the live FundingBox application fields, character limits, declarations and requested uploads directly; the narrative file is not the application form.
- Reconcile the final proposal with any mentor-approved changes and the binding Sub-Grant Agreement.
- Verify the final call deadline and submission timezone immediately before submission.

## 5. Managed residual risks

- **One robot embodiment:** Topic 7's broader ecosystem context values robot variation. The project deliberately uses one arm to protect feasibility. State this limitation plainly; do not imply multi-embodiment validation.
- **Longer-horizon breadth:** stacking provides a bounded multi-step dependency task. Tool use remains a stretch objective and is not required for core acceptance.
- **Simulation transfer:** all results are simulated; no physical-robot or sim-to-real performance claim is supported by this project scope.
- **Impact/adoption:** user groups and downstream uses are plausible target audiences, not confirmed customers, partners or adopters. Independent uptake and environmental benefit remain unproven.
- **Optional obstacles/collision checks:** include only after the selected robot model and geometry support reliable collision validation.

## 6. Reviewer-perspective assessment

### What is persuasive

- The proposal is unusually explicit about the data product: it describes linked plans, machine validation, robot execution, failure evidence, human diagnosis, repair revisions and outcomes rather than presenting a game as the end product.
- The first pick-and-place vertical slice gives the delivery plan a credible technical entry point, while sorting and stacking add distinct mapping and dependency reasoning without introducing a second robot.
- The proposal avoids claiming a general-purpose robotics model, physical-robot transfer, confirmed customers, platform access or validated learning gains.
- The three-axis evaluation model and privacy/rights release gates make the intended evidence and limitations more transparent.

### Questions a reviewer is likely to raise

1. **What is genuinely new compared with existing human-in-the-loop replanning tools?** The answer should remain the reproducible, gamified, episode-level data-capture and benchmark workflow—not a claim to invent human feedback or replanning. The related-work comparison is a useful start, but the final literature check and exact bibliographic verification are still required.
2. **Why is one arm enough for Topic 7?** Explain the deliberate feasibility trade-off and the three task families' distinct reasoning demands. Acknowledge that transfer across robot embodiments is outside the evidence and funded scope.
3. **Will the resulting dataset be useful at the proposed scale?** The proposal appropriately avoids promising 200 episodes. It should show at least a small, high-quality sample with complete event links, meaningful negative examples and a reproducible benchmark before making utility claims.
4. **Can the selected arm actually execute the tasks?** No narrative argument substitutes for the Unity/xArm import smoke test, IK/reachability map, gripper/TCP verification and a working pick-and-place recovery trace.
5. **How will human annotations be reliable?** The rubric, reviewer guidance, language/accessibility controls and reviewer-agreement pilot must be operationalised; the current rubric is explicitly formative.
6. **Can the applicant deliver the full scope?** The proposal needs truthful evidence for the founder-led delivery model, role coverage, availability, costed budget and milestone cash flow. These cannot be inferred from the technical documents.

### Final narrative improvements before external submission

- Keep the executive summary focused on the deliverable trio: runnable capture tool, validated demonstration dataset, and reproducible benchmark package. Do not call the project a general robotics platform or imply model-training outcomes.
- Include one concise, concrete episode example in the application narrative if space permits: initial plan → machine-evidenced unreachable pose → human diagnosis/explanation → corrected pose → accepted revalidation → autonomous retry → exported episode. This makes the data contribution immediately legible.
- State the one-arm limitation once as a conscious scope choice, then emphasise the distinct task structures (pose feasibility, object-destination mapping, precedence/support dependencies).
- Present all numerical targets as provisional until a prototype baseline exists; disclose denominators and test conditions in final reporting.
- Ensure the first demonstrator is described consistently as a pre-submission feasibility slice, not as the complete funded deliverable.

## 7. Final readiness status

| Readiness area | Status |
|---|---|
| Narrative and design consistency | Reviewed; core documents aligned |
| Topic 7 requirement mapping | Reviewed against published call documents; residual embodiment breadth gap remains |
| Unity prototype and technical validation | Not completed |
| Dataset schemas and real episode evidence | Not implemented |
| User testing and rubric calibration | Not completed |
| Applicant eligibility and team evidence | Applicant confirmation required |
| Budget and cash-flow plan | Applicant inputs required |
| Privacy, licensing and warranty evidence | Operational/legal decisions and rights audit required |
| Live FundingBox form | Not reviewed; account-accessible fields remain to be checked |

**Overall decision: design/narrative review passed with managed risks; not submission-ready.** Do not start a full Unity implementation, sign a warranty, promise public release of participant annotations, or submit the application until the applicable blockers above are resolved.
