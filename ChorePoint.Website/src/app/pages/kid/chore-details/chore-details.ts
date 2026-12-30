import { AsyncPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faArrowLeft, faSpinner } from '@fortawesome/free-solid-svg-icons';
import { ChoreFrequency } from '../../../core/types/enums/parent/chore-frequency';
import { LoadingScreen } from '../../common/loading-screen/loading-screen';
import { Chore } from '../../../core/types/dtos/parent/chore';
import { ChoreDifficulty } from '../../../core/types/enums/parent/chore-difficulty';
import { CommonChoreService } from '../../../core/services/common/chore/chore.service';
import { CommonChoreSubmissionService } from '../../../core/services/common/chore-submission/chore-submission.service';
import { LoadingEmoji } from '../../../components/common/loading-emoji/loading-emoji';

@Component({
  selector: 'app-chore-details',
  imports: [FontAwesomeModule, LoadingScreen, AsyncPipe, LoadingEmoji],
  templateUrl: './chore-details.html',
  styleUrl: './chore-details.scss',
})
export class ChoreDetails implements OnInit {
  private choreService = inject(CommonChoreService);
  private choreSubmissionService = inject(CommonChoreSubmissionService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  vm = {
    chore: signal<Chore | null>(null),
    canBeCompleted: signal(false),
    loading: signal(false),
    submitted: signal(false),
  };

  spinner = faSpinner;
  backArrow = faArrowLeft;

  Frequency = ChoreFrequency;
  Difficulty = ChoreDifficulty;

  ngOnInit() {
    this.initChore();
  }

  private initChore() {
    const id = this.getChoreIdFromRoute();
    if (id) this.loadChore(id);
  }

  private getChoreIdFromRoute(): number | null {
    const choreId = this.route.snapshot.paramMap.get('id');
    return choreId ? +choreId : null;
  }

  private loadChore(id: number) {
    this.choreService.getById$(id).subscribe({
      next: (chore) => this.vm.chore.set(chore),
    });

    this.choreService.getCanBeCompletedById(id).subscribe({
      next: (canBeCompleted) => {
        this.vm.canBeCompleted.set(canBeCompleted);
      },
    });
  }

  backToDashboard() {
    this.router.navigate(['/kid/chores']);
  }

  markComplete() {
    this.vm.loading.set(true);

    this.choreSubmissionService.completeChore(this.vm.chore()!.choreId).subscribe({
      next: () => {
        this.initChore();
        this.vm.loading.set(false);
      },
      error: () => {
        this.vm.loading.set(false);
      },
    });
  }
}
