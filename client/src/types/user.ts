export type User = {
  id: string;
  displayName: string;
  email: string;
  imageUrl?: string;
  token: string;
  roles: string[];
};

export type LoginCreds = {
  email: string;
  password: string;
};

export type RegisterCreds = {
  displayName: string;
  email: string;
  password: string;
  gender: string;
  dateOfBirth: string;
  city: string;
  country: string;
};
