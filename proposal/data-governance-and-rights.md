# RoboQuest — Data Governance, User Testing and Rights Plan

**Document status:** Proposed operational policy baseline v0.1  
**Scope:** Synthetic simulation records, human annotations from optional user testing, software, simulation assets and project deliverables.  
**Important:** This document defines controls to implement. It is not legal advice, proof of compliance, or confirmation that a hosting provider, licence, consent process or asset has already been selected.

## 1. Data categories and collection boundary

RoboQuest will distinguish the following categories:

1. **Synthetic simulation data:** robot and object states, poses, task goals, action-card plans, validation results, scripted failures, recovery actions, outcomes, configuration identifiers and benchmark results.
2. **Human annotations:** selected diagnosis labels, optional free-text explanations, plan edits, repair choices, hint requests and task feedback.
3. **Operational metadata:** application/build version, simulator configuration, deterministic seed where supported, event sequence and technical error information required to reproduce or validate an episode.
4. **Consent and contact records:** where human testing is conducted, any consent record or optional contact details required for scheduling or withdrawal. These records are kept separately from episode data.

The minimum dataset does not require audio, camera footage, screen recordings, real-world robot telemetry, biometric identification, health data, physiological measurements or special-category personal data. These categories are excluded from the initial collection scope. Optional replay/video capture is disabled by default and requires a separate documented review before use.

## 2. User-testing protocol

- Recruit adult volunteers only for the initial usability and annotation-quality evaluation. Do not recruit minors in the initial study.
- Before a session, provide a plain-language notice describing the study purpose, collected fields, whether participation is recorded, intended dataset access tier, retention approach, contact route and withdrawal procedure.
- Participation must be voluntary. Obtain affirmative informed consent before collecting research annotations. Do not make access to unrelated services conditional on participation.
- Do not request names, email addresses, account handles, precise location, employer details or other direct identifiers inside the simulation. If contact details are needed for scheduling, keep them in a separate restricted system and do not export them with episodes.
- Use random session identifiers. Use a participant code only if longitudinal or participant-level analysis is necessary; keep any re-identification key separate with restricted access.
- Provide the same core task success rules in guided and challenge modes. Record hints and assistance so that differences in support are visible in analysis.
- Explain that free-text explanations should describe the task and failure, not include personal or confidential information.
- Record session-level consent/protocol references in restricted study administration records. Public episode files contain no consent form, contact information or direct identity.
- Define the retention period, withdrawal cut-off and contact route in the participant notice before the first session. Do not invent a retention promise after collection has begun.

## 3. Data minimisation, review and release

Before any external or public release:

1. Run automated checks for direct identifiers and known prohibited fields.
2. Manually review free-text explanations and feedback for accidental personal, confidential or third-party information.
3. Remove or redact unnecessary content; if safe redaction is not reliable, exclude the affected record from the release while preserving an appropriately labelled internal quality record where lawful.
4. Confirm that the release contains no direct participant identity, contact details, IP address, device identifier, credentials, secrets or unnecessary operational logs.
5. Confirm that the consent/notice covers the intended access tier and reuse. Do not publish human annotations under a broader licence than participants were told about.
6. Attach the dataset version, schema, data dictionary, provenance, licence, access classification, validation report and privacy-review status.

Synthetic simulation state may be reusable, but human-authored explanations are not automatically treated as unrestricted synthetic data. Their release is subject to the participant notice, applicable rights and the review above.

## 4. Hosting, transfer and access controls

The project will use an EU/EEA-hosted storage and processing location as the default design target, subject to confirmation that the selected service and contract satisfy the call's applicable data-sovereignty requirements. No provider, country, region or GRAIL transfer interface is claimed to have been selected at this stage.

Before collecting user data, the applicant must record:

- the legal entity acting as controller and, where applicable, each processor;
- storage and backup regions, processing locations and administrator access locations;
- processor agreements and any required transfer safeguards;
- role-based access, least-privilege permissions, multi-factor authentication where available, encryption in transit and at rest, and access logging;
- separation of consent/contact records from episode exports;
- backup, incident handling, retention and secure deletion procedures;
- the approved transfer route and access tier for any GRAIL or third-party delivery.

Only the minimum authorised project personnel should access identifiable study administration records. Public or protected dataset exports must not contain credentials, secrets, private keys or production access tokens. Transfers must use authenticated encrypted channels; public links or personal file-sharing accounts are not acceptable for restricted records.

## 5. Software, asset and dataset rights register

Maintain a version-controlled register for every third-party or internally created component used in the project. At minimum record:

| Register field | Required evidence |
|---|---|
| Component identity | Name, version, source and intended use. |
| Rights holder / origin | Creator, supplier or repository and provenance. |
| Licence / terms | Exact licence identifier or applicable written terms and a retained copy/link. |
| Permitted use | Modification, commercial/non-commercial use, redistribution and inclusion in source or binary releases. |
| Restrictions | Attribution, share-alike, non-commercial, no-redistribution, patent, trademark or other conditions. |
| Project decision | Approved, replace, obtain permission, or exclude; include reviewer and date. |

Apply the register to Unity packages, code libraries, robot models, meshes, textures, fonts, sounds, sample scenes, tutorials, benchmark content and any external dataset. Prefer original project-created assets or assets with clear permissions for the intended use and redistribution. A Unity Asset Store purchase or availability in a public repository must not be assumed to grant redistribution rights for the source asset.

Do not include a third-party asset in a public source/data package unless its licence explicitly permits that distribution. Where only runtime use is permitted, keep the asset out of the redistributable package and document the dependency and acquisition route. Replace assets with unclear or incompatible rights before release.

Choose separate licences for software, documentation and dataset only after checking the call, Sub-Grant Agreement, third-party rights and participant notice. Do not promise an open licence for material whose rights are not controlled by the applicant.

## 6. Warranty and delivery assurance

For every applicable deliverable set, prepare a written warranty in the form and scope required by the call and Sub-Grant Agreement. The warranty review must cover the legality of collection, provision and intended use under applicable law, as well as ownership/permission, licence compatibility, privacy, consent, provenance and known restrictions. A generic statement that the software is provided "as is" is not a substitute for the required project warranty.

Maintain a warranty register linking each deliverable/version to its rights review, data/privacy review, known limitations, supporting evidence, responsible reviewer and warranty document. Do not sign a warranty for an asset or dataset until its provenance and permitted use have been checked.

## 7. Pre-collection and pre-release gates

**Before first human test:** approve the participant notice and consent text; identify the controller and processors; set retention and withdrawal rules; confirm storage/processing locations; test separation of consent records; and verify that prohibited fields are not collected.

**Before each dataset release:** run schema and privacy validation; manually review free text; check participant notice/licence compatibility; verify provenance and asset rights; confirm access tier and storage/transfer route; publish the data dictionary, validation report and limitations; and obtain the required internal approval.

**Before each software/deliverable release:** complete the software/asset bill of materials, licence compatibility review, source/binary packaging check and applicable written warranty.

## 8. Decisions still requiring applicant confirmation

- Applicant legal identity and controller contact details.
- Selected EU/EEA storage and processing provider/regions, backup locations and processor terms.
- Exact retention period, withdrawal cut-off and participant contact route.
- Final participant notice and consent wording, reviewed for the actual study and applicable jurisdiction.
- Final software, documentation and dataset licences.
- Completed asset/library/robot-model rights register.
- Exact GRAIL data-access tier and transfer procedure once agreed with the programme.
- Named person responsible for privacy, rights and release approval.

