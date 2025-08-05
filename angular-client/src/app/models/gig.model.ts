export interface GigItem {
  id: string;
  title: string;
  description: string;
  location: string;
  createdAt: string;
  status: string;
  helpPointsReward: number;
  ownerId: string;
}

export interface CreateGigDto {
  title: string;
  description: string;
  location: string;
  helpPointsReward: number;
  ownerId: string;
}