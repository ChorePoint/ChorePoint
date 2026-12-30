import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LoadingScreen } from '../../common/loading-screen/loading-screen';
import { Header } from '../../../components/common/header/header';
import { GetBonus, GetDaily, GetWeekly } from '../../../core/services/common/chore/chore.helpers';
import { TimeFrame } from '../../../core/types/enums/common/timeframe';
import { ChoreFrequency } from '../../../core/types/enums/parent/chore-frequency';
import { ChoreCardWrapper } from '../../../components/common/chore-card-wrapper/chore-card-wrapper';
import { ToastPopup } from '../../../components/common/toast-popup/toast-popup';
import { CommonChoreService } from '../../../core/services/common/chore/chore.service';

@Component({
  selector: 'app-kid-chores-home',
  imports: [LoadingScreen, Header, RouterLink, ChoreCardWrapper, ToastPopup],
  templateUrl: './chores-home.html',
  styleUrl: './chores-home.scss',
})
export class KidChoresHome {
  private choreService = inject(CommonChoreService);

  selectedFrequency: ChoreFrequency | null = null;

  ChoreFrequency: typeof ChoreFrequency = ChoreFrequency;
  TimeFrame: typeof TimeFrame = TimeFrame;

  vm = {
    chores: this.choreService.chores,

    dailyChores: computed(() => GetDaily(this.choreService.chores())),
    weeklyChores: computed(() => GetWeekly(this.choreService.chores())),
    bonusChores: computed(() => GetBonus(this.choreService.chores())),
  };

  filterByFrequency(frequency: ChoreFrequency | null) {
    this.selectedFrequency = frequency;
  }
  isSelectedFrequency(frequency: ChoreFrequency) {
    return this.selectedFrequency === frequency || this.selectedFrequency === null;
  }
}
