angular.module('Invoicing').directive('agency', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/AgencyModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openAgencyModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentAgency = model ? angular.copy(model) : {};
                $('#AgencyDetailsModal').modal('show');
            };

            // Save
            $scope.AgencySave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateAgency/' + $scope.currentAgency.id
                    : '/Master/CreateAgency';

                $http.post(url, $scope.currentAgency).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Agency Added');
                        $scope.onSuccess();
                        $('#AgencyDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add agency');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openAgencyModal(data);
                };
            }
        }
    };
});
