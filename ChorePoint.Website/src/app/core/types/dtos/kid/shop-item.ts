import { BaseShopItem } from '../common/shop-item';

export type KidShopItem = BaseShopItem & {
  pendingApproval: boolean;
  isActive: boolean;
};
