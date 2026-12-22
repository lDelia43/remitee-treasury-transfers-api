# Workflow

After its first commit, `main` only changes through pull requests, and it always builds.

1. **Issue.** It says what is asked and how to know that it is done. Title: `[Area] What changes`.
2. **Branch.** It leaves from `main` as `type/issue-description`: `feat/5-money-and-currency`.
3. **Commits.** They follow Conventional Commits: `feat(domain): convert money between currencies`.
4. **Pull request.** Its title reads like a commit, and its description starts with `Closes #5` and shows where each acceptance criterion is met. A change in behaviour brings its tests, its documentation and the result of running it.
5. **Merge.** With a merge commit, so that the history keeps each branch.

When a change needs another one that is not merged yet, its branch leaves from that other branch and its pull request says so. They are merged in order.

Types: `feat`, `fix`, `refactor`, `test`, `docs`, `ci` and `chore`.
