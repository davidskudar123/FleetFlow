import axios from 'axios';

interface ApiProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export function getApiErrorMessage(
  error: unknown
): string {

  if (axios.isAxiosError<ApiProblemDetails>(error)) {

    const problem = error.response?.data;

    if (problem?.errors) {

      const messages = Object.values(
        problem.errors
      ).flat();

      if (messages.length > 0) {
        return messages.join(' ');
      }
    }

    if (problem?.detail) {
      return problem.detail;
    }

    if (problem?.title) {
      return problem.title;
    }

    if (!error.response) {
      return 'Unable to connect to the server.';
    }

    return `Request failed (${error.response.status}).`;
  }

  return 'An unexpected error occurred.';
}