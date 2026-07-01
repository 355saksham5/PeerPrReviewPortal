export function isSafeGithubUrl(url: string): boolean {
  try {
    const parsed = new URL(url);
    return parsed.protocol === 'https:' && parsed.hostname === 'github.com';
  } catch {
    return false;
  }
}

export function isValidGithubPullRequestUrl(url: string): boolean {
  if (!isSafeGithubUrl(url)) {
    return false;
  }

  const segments = parsedPathSegments(url);
  return segments.length >= 4 && segments[2] === 'pull';
}

function parsedPathSegments(url: string): string[] {
  return new URL(url).pathname.split('/').filter(Boolean);
}
