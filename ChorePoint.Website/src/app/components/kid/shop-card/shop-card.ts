import {
  AfterViewInit,
  Component,
  ElementRef,
  inject,
  Input,
  Renderer2,
  ViewChild,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { KidShopItem } from '../../../core/types/dtos/kid/shop-item';

@Component({
  selector: 'app-kid-shop-card',
  imports: [RouterLink],
  templateUrl: './shop-card.html',
  styleUrl: './shop-card.scss',
})
export class KidShopCard implements AfterViewInit {
  private renderer = inject(Renderer2);

  @Input() shopItem!: KidShopItem;

  @ViewChild('menu') menu!: ElementRef;
  @ViewChild('toggle') toggle!: ElementRef;

  contextMenuOpen = false;

  ngAfterViewInit() {
    this.renderer.listen('window', 'click', (e: MouseEvent) => {
      const target = e.target as Node;

      if (target == this.toggle.nativeElement) {
        this.contextMenuOpen = !this.contextMenuOpen;
      }

      if (
        this.contextMenuOpen &&
        !this.menu.nativeElement.contains(target) &&
        !this.toggle.nativeElement.contains(target)
      ) {
        this.contextMenuOpen = false;
      }
    });
  }
}
