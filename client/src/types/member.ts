export type Member = {
  id: string;
  imageUrl?: string;
  description?: string;
  dateOfBirth: string;
  created: string;
  lastActive: string;
  displayName: string;
  gender: string;
  city: string;
  country: string;
};

export type Photo = {
  id: number;
  url: string;
  isApproved: boolean;
  publicId?: string;
  memberId: string;
};

export type PhotosForApproval = {
  photoId: number;
  url: string;
  isApproved: boolean;
};

export type EditableMember = {
  displayName: string;
  description?: string;
  city: string;
  country: string;
};

export class PagingParams {
  pageNumber = 1;
  pageSize = 10;
}

export class MemberParams extends PagingParams {
  gender?: string;
  minAge = 18;
  maxAge = 100;
  orderBy = 'lastActive';
}

export class LikesParams extends PagingParams {
  memberId?: string;
  predicate = 'liked';
}
