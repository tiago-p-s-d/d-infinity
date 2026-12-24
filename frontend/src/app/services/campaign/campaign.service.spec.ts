import { environment } from '../../../environments/environment';
import { describeServiceEndpoints } from '../../testing/crud-service-test.helper';
import { CampaignService } from './campaign.service';

const base = `${environment.apiUrl}/campaign`;

describeServiceEndpoints('CampaignService', CampaignService, [
  {
    name: 'list my campaigns',
    call: (s) => s.getCampaigns(),
    expectedMethod: 'GET',
    expectedUrl: base,
    mockResponse: [],
  },
  {
    name: 'create campaign',
    call: (s) => s.createCampaign({ campaignName: 'Test', systemId: 1 }),
    expectedMethod: 'POST',
    expectedUrl: `${base}/create`,
    expectedBody: { campaignName: 'Test', systemId: 1 },
  },
  {
    name: 'update campaign',
    call: (s) => s.updateCampaign(25, { campaignName: 'Updated', systemId: 1 }),
    expectedMethod: 'PUT',
    expectedUrl: `${base}/25`,
    expectedBody: { campaignName: 'Updated', systemId: 1 },
  },
  {
    name: 'delete campaign',
    call: (s) => s.deleteCampaign(25),
    expectedMethod: 'DELETE',
    expectedUrl: `${base}/25`,
  },
  {
    name: 'join campaign',
    call: (s) => s.joinCampaign('ABC123'),
    expectedMethod: 'POST',
    expectedUrl: `${base}/join/ABC123`,
  },
]);
