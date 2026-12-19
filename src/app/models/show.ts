
export interface Show {
  id: number;
  name: string;
  image: {
    medium: string;
    original: string;
  } | null;
  language: string | null;
  genres: string[];
  rating: {
    average: number | null;
  } | null;
  runtime: number | null;
  averageRuntime?: number | null;
  status: string | null;
  premiered: string | null;
  ended: string | null;
  officialSite: string | null;
  summary: string | null;
  network?: {
    name: string;
  } | null;
  webChannel?: {
    name: string;
  } | null;
  schedule?: {
    time: string;
    days: string[];
  };
}