---
name: notion-task-writer
description: Turn vague task notes into well-described Jira-style tasks (Epic, Story, Task, Spike) with story points, and output them in a format that imports into the user's Notion Kanban board (CSV plus page bodies). Use whenever the user pastes rough task ideas, a to-do list, or asks for tasks, epics or stories for the Notion board.
---

# Notion task writer

Converts rough notes into solid, estimated tasks for the user's Notion board "Billing System 2.0" and produces files that can be imported into Notion. This skill was created from the first planning session and every later input must be processed the same way.

Never implement the work. This skill only writes and estimates tasks.

## Inputs

A list of rough tasks, usually with unstructured details, opinions and open questions. The user writes informally; extract the intent and keep every detail they gave.

## Process

1. **Read the codebase before writing.** Find the real projects, files, classes and config the task touches, and name them in the description. Check that claims are true (for example run `dotnet build` on a project before saying it fails). Do not describe code you have not read.
2. **Look for hidden facts.** Compare the request with what the code actually does. Examples from the first session: the invoice message was never published, the test project failed to restore, the front end was not in the repo. Put these findings into the tasks they affect.
3. **Split into a hierarchy**: Epic -> Story -> Task or Spike. An Epic is a goal of several weeks, a Story is a deliverable slice, a Task is one piece of work a person can finish and review, a Spike is an investigation or a decision. A Task or Spike may also sit directly under an Epic if no Story fits.
4. **Handle ambiguity with Spikes.** If the input is a question, a "maybe", or can be read two ways, do not guess. Create a Spike under the relevant Story, quote the user's original wording in the body (`Original wording: "..."`), list the readings or options, and give a recommendation. Tasks that depend on it list it in `Depends`. Never silently drop an unclear item.
5. **Write each item** in the format below.
6. **Estimate** every Task and Spike in story points with a one-sentence reason (rules below). Epics and Stories get no points; Notion rolls them up.
7. **Write the source file** `.agents/tasks/notion/<yyyy-mm-dd>-<short-batch-name>/tasks.md`.
8. **Build and validate**: run the script, fix every validation error, and run it again until it is clean.
9. **Dry-run the import** when the user wants API import, and report totals.
10. **Reply briefly**: counts, story points per epic, the decisions and open questions the user must answer, and where the files are. Do not paste the whole task list into the chat.

Commands (Windows PowerShell 5.1 or 7), from the repo root:

```powershell
$s = ".kiro/skills/notion-task-writer/scripts/notion-tasks.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File $s -Command Build -Source .agents/tasks/notion/<batch>/tasks.md
powershell -NoProfile -ExecutionPolicy Bypass -File $s -Command Import -Source .agents/tasks/notion/<batch>/tasks.md -DryRun
```

`Build` writes `tasks.csv` and `pages/<Ref>.md` next to the source. Do not run the real `Import` or `CreateDatabase` commands yourself: they send data to Notion with the user's token. Give the user the command and let them run it.

## Source file format

One item per H1 heading: `# <Ref> | <Title>`. A metadata block follows directly, then a blank line, then the body.

```markdown
# T1.2.3 | [BE] Add local file storage for invoice PDFs
Parent: S1.2
Depends: T1.1.1, K1.2.1
Priority: High
Points: 3
Why: One new service plus static file hosting, and a small namespace move.
Summary: One or two sentences for the board card (max 300 characters).

Description of what to do, in plain paragraphs, with real file and class names.

## Requirements
- Bullet per requirement.

## Acceptance criteria
- [ ] Verifiable outcome.
```

Rules:

- **Ref**: first letter gives the type: `E` Epic, `S` Story, `T` Task, `K` Spike (spiKe). Use dotted numbering that mirrors the hierarchy: `E1`, `S1.1`, `T1.1.1`, `K1.2.1`. Refs are unique inside one file. The script stores `<batch-folder>/<Ref>` in Notion, so batches never collide. To attach a new item to something already in Notion use `Parent: <batch-folder>/<Ref>`.
- Parents must come before their children in the file.
- **Metadata keys**: `Parent`, `Depends` (comma separated refs), `Priority` (Highest, High, Medium, Low; default Medium), `Points`, `Why` (required with Points), `Summary` (required), optional `Area`, `Stage`, `Due`.
- **Body**: H1 is reserved for item headings, so use `##` and `###` inside bodies. Use bullets, checkboxes, `**bold**`, `` `code` `` and links. No tables or nested lists (the Notion importer does not convert them).
- Every item ends with `## Acceptance criteria` as the last section. The script inserts `## Estimate` with the points and the `Why` text just above it, and a `Depends on` line at the top, so do not write those by hand.
- Requirements are written inside the description as a `## Requirements` section. Do not add `Goal` or `Context` sections: the validator rejects them. Open questions are not a section; they become nested Spikes. A Spike may use `## Questions to answer` instead of `## Requirements`.
- Epics: description of the scope and what is wrong today, then acceptance criteria. Stories: short description, requirements only if the story adds any, acceptance criteria.

## Naming

Short and concise, as if telling a colleague to do it: verb first, plain words, under 90 characters, no ticket numbers. Start with the work-type tag in square brackets:

| Tag | Use for |
|---|---|
| `[BE]` | Back end, API, database, domain logic, back-end tests |
| `[FE]` | Front end |
| `[AWS]` | AWS-specific work (Lambda, SQS, S3, IAM) |
| `[SRE]` | Infrastructure, Docker, CI/CD, observability |
| `[QA]` | Manual verification and test runs |

Titles must be unique across the board because the Notion parent link is matched by title when importing from CSV.

## Estimating (story points)

Based on actual complexity: how many layers and files it touches, how much is unknown, how much needs tests.

| Points | Meaning |
|---|---|
| 1 | Trivial and known: one setting or one line, no design |
| 2 | Small: a few files in one layer, clear approach |
| 3 | Moderate: one feature slice, some design, tests included |
| 5 | Large: several layers or new project, or unfamiliar technology, security-sensitive logic |
| 8 | Very large or risky: only use if it cannot be split; prefer splitting |

Anything above 8 must be split. Spikes are time-boxed: 1 to 3 points. Estimates include writing the tests for the new code. Always give the reason in `Why`.

## Priority

- High: blocks other items, or is a defect that stops the main workflow.
- Medium: normal planned work.
- Low: optional, or decided later.
- Highest: only for production incidents; do not use for planning.

## Boundaries

- Do not invent scope. If something is useful but was not asked for, either leave it out or add it as a clearly marked separate task the user can drop. Say so in the reply.
- Do not guess external facts. Check versions, licences and platform support with a web search when the task depends on them, and keep the claim hedged in the task if you could not confirm it.
- Keep the user's decisions: if they said a library, a flow or a rule, it goes into the task as written.
- Reply in the user's language; task text is in English unless the user asks otherwise.
- Commit messages, if asked to commit: one short line, Conventional Commits.

## Notion side

Schema, setup, views and the import procedure are in `reference/notion-database.md`. Read it when the user asks about importing, the board layout, or changing columns. The columns in the generated CSV are, in order:

`Task, Ref, Type, Area, Stage, Priority, Story Points, Parent item, Due Date, Description`

If the user changes the Notion layout, update `$script:CsvColumns` and the property builders in `scripts/notion-tasks.ps1` and the table in the reference file together.
