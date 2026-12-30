import { Component, Input } from '@angular/core';
import { RouterLink, RouterModule } from '@angular/router';
import { FooterOption } from './footer-option';

@Component({
  selector: 'app-dashboard-footer-menu',
  imports: [RouterLink, RouterModule],
  templateUrl: './dashboard-footer-menu.html',
  styleUrl: './dashboard-footer-menu.scss',
})
export class DashboardFooterMenu {
  @Input() footerOptions!: FooterOption[];
}
