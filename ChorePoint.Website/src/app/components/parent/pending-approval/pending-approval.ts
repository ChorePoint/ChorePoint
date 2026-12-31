import { DatePipe } from '@angular/common';
import { Component, EventEmitter, inject, Input, Output } from '@angular/core';
import { ButtonType, IPendingApproval } from './types';
import { LoadingEmoji } from '../../common/loading-emoji/loading-emoji';
import { ChoreSubmissionService } from '../../../core/services/parent/chore-submission/chore-submission.service';
import { Review } from '../../../core/services/parent/chore-submission/chore-submission.dtos';

@Component({
  selector: 'app-pending-approval',
  imports: [DatePipe, LoadingEmoji],
  templateUrl: './pending-approval.html',
  styleUrl: './pending-approval.scss',
})
export class PendingApproval {
  private choreSubmissionService = inject(ChoreSubmissionService);

  @Input() pendingApproval!: IPendingApproval;
  @Input() loading = false;

  @Output() refresh = new EventEmitter<void>();

  loadingButton: ButtonType | null = null;

  ButtonType: typeof ButtonType = ButtonType;

  review(approve: boolean) {
    this.loading = true;
    this.loadingButton = approve ? ButtonType.Approve : ButtonType.Reject;

    const review: Review = {
      choreSubmissionId: this.pendingApproval.id,
      reviewNotes: 'Chore reviewed',
      approve: approve,
    };

    this.choreSubmissionService.reviewChore$(review).subscribe({
      next: () => {
        this.refresh.emit();
      },
    });
  }
}
