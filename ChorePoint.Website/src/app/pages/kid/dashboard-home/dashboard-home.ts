import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LoadingScreen } from '../../common/loading-screen/loading-screen';
import { Header } from '../../../components/common/header/header';
import { KidIdentityService } from '../../../core/services/kid/identity/kid-identity.service';
import { CommonChoreService } from '../../../core/services/common/chore/chore.service';
import { ChoreFrequency } from '../../../core/types/enums/parent/chore-frequency';
import { CommonChoreSubmissionService } from '../../../core/services/common/chore-submission/chore-submission.service';
import { Chore } from '../../../core/types/dtos/parent/chore';

@Component({
  selector: 'app-kid-dashboard-home',
  imports: [LoadingScreen, Header, RouterLink],
  templateUrl: './dashboard-home.html',
  styleUrl: './dashboard-home.scss',
})
export class KidDashboardHome implements OnInit {
  private kidService = inject(KidIdentityService);
  private choreService = inject(CommonChoreService);
  private choreSubmissionService = inject(CommonChoreSubmissionService);

  loading = signal(false);

  vm = {
    identity: this.kidService.identity,
    chores: signal<Chore[]>([]),
    submissions: this.choreSubmissionService.choreSubmissions,
  };

  ngOnInit() {
    this.choreService.getDueToday$().subscribe({
      next: (chores) => this.vm.chores.set(chores),
    });
  }

  // getChoresToCompleteToday() {
  //   const today = new Date().getDay();
  //
  //   return this.vm
  //     .chores()
  //     ?.filter((chore) => chore.frequency == ChoreFrequency.Daily || chore.dueDay == today);
  // }

  submitChore(choreId: number) {
    this.loading.set(true);

    this.choreSubmissionService.completeChore(choreId).subscribe({
      next: () => {
        this.vm.chores.set(this.vm.chores().filter((chore) => chore.choreId === choreId));
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      },
    });
  }
}
