import { environment } from '../../../environments/environment';

export const authConfig = {
  authorizeUrl: environment.githubAuthorizeUrl,
  clientId: environment.githubClientId,
  callBackUrl: environment.callbackUrl,
};
