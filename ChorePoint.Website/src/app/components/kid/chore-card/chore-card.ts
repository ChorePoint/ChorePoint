import { TitleCasePipe } from '@angular/common';
import { Component, inject, Input, Renderer2 } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Chore } from '../../../core/types/dtos/parent/chore';
import { TimeFrame } from '../../../core/types/enums/common/timeframe';
import { LoadingAction, LoadingType } from '../../../core/types/enums/common/loading-action';
import { LoadingEmoji } from '../../common/loading-emoji/loading-emoji';
import { DEFAULT_DELETE_STATE } from '../../common/shop-card/const';

@Component({
  selector: 'kid-chore-card',
  imports: [TitleCasePipe, RouterLink, LoadingEmoji, LoadingEmoji, RouterLink],
  templateUrl: './chore-card.html',
  styleUrl: './chore-card.scss',
})
export class ChoreCard {
  private renderer = inject(Renderer2);

  @Input() chore!: Chore;
  @Input() timeframe!: TimeFrame;
  @Input() loadingAction: LoadingAction | null = null;

  deleteState = DEFAULT_DELETE_STATE;

  LoadingType = LoadingType;
}
