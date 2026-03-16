# APBD Git Tutorial
"Task 6: Practicing Rebase."
## Task 6 - Rebase progress

Fast-forward: This occurs when the base branch (e.g., master) has not moved forward or received any new commits since the feature branch was created. Git simply moves the pointer of the base branch to the latest commit of the feature branch, resulting in a straight linear history.
Merge Commit: This is created when the two branches have diverged, meaning both the base branch and the feature branch have received new, independent commits. Git must create a new "merge commit" to tie the two separate histories back together

Merge: Preserves the complete history of exactly how and when branches were created and joined. It creates a "fork and join" visual in the log (a non-linear history).
Rebase: Rewrites the project history by moving the entire feature branch so that it begins at the tip of the base branch. This results in a much cleaner, perfectly linear history that looks as if all work happened in a single sequence.

The Conflict: A conflict was triggered by modifying the same line of code in Program.cs differently on both the master branch and the feature-conflict branch.
The Resolution: The conflict was resolved manually (using Rider's Merge Tool) by reviewing both versions of the code and deciding which logic should remain. Rather than just deleting conflict markers, the final code was tested to ensure it remained functional. Finally, the resolved state was staged and committed to finish the merge/rebase operation