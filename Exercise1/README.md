# APBD - Tutorial 1 (Git and GitHub)

## Task Answers

### 1. Fast-forward vs. Merge Commit
A **Fast-forward** occurs when the target branch has no new commits since the feature branch was created; Git simply moves the pointer forward. A **Merge Commit** is created when the branches have diverged, requiring a new commit to join the two different histories.

### 2. Merge vs. Rebase
**Merge** preserves the chronological history and shows exactly where branches split and joined (non-linear). **Rebase** rewrites history by placing the feature commits on top of the latest master commit, creating a clean, straight line (linear).

### 3. Conflict Resolution
I created a conflict by modifying the same line in `Program.cs` on two different branches. I resolved it using the Rider Merge Tool, manually selecting the correct logic to keep and ensuring the code remained functional before finalizing the merge.